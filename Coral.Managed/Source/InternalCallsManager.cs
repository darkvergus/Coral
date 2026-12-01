using System;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Coral.Managed.Interop
{
	internal static class InternalCallsManager
	{
		[UnmanagedCallersOnly]
		internal static void SetInternalCalls(int InAssemblyLoadContextId, IntPtr InInternalCalls, int InLength)
		{
			NativeArray<InternalCall> internalCalls = new(InInternalCalls, IntPtr.Zero, InLength);

			try
			{
				for (int i = 0; i < internalCalls.Length; i++)
				{
					InternalCall internalCall = internalCalls[i];
					string? name = internalCall.Name;

					if (name == null)
					{
						ManagedHost.LogMessage($"Cannot register internal at index '{i}' call with null name!", MessageLevel.Error);
						continue;
					}

					int fieldNameStart = name.IndexOf('+');
					int fieldNameEnd = name.IndexOf(",", fieldNameStart, StringComparison.CurrentCulture);
					string fieldName = name.Substring(fieldNameStart + 1, fieldNameEnd - fieldNameStart - 1);
					string containingTypeName = name.Remove(fieldNameStart, fieldNameEnd - fieldNameStart);

					Type? type = TypeInterface.FindType(InAssemblyLoadContextId, containingTypeName);

					if (type == null)
					{
						ManagedHost.LogMessage($"Cannot register internal call '{name}', failed to type '{containingTypeName}'.", MessageLevel.Error);
						continue;
					}

					BindingFlags bindingFlags = BindingFlags.Static | BindingFlags.NonPublic;
					FieldInfo? field = type.GetFields(bindingFlags).FirstOrDefault(field => field.Name == fieldName);

					if (field == null)
					{
						ManagedHost.LogMessage($"Cannot register internal '{name}', failed to find it in type '{containingTypeName}'", MessageLevel.Error);
						continue;
					}

					if (!field.FieldType.IsFunctionPointer)
					{
						ManagedHost.LogMessage($"Field '{name}' is not a function pointer type!", MessageLevel.Error);
						continue;
					}

					field.SetValue(null, internalCall.NativeFunctionPtr);
				}
			}
			catch (Exception ex)
			{
				ManagedHost.HandleException(ex);
			}
		}
	}
}