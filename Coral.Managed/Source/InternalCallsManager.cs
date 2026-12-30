using System;
using System.Collections.Generic;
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
			Dictionary<string, Dictionary<string, FieldInfo>?> containers = [];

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

					if (!containers.TryGetValue(containingTypeName, out Dictionary<string, FieldInfo>? fields))
					{
						fields = TypeInterface.FindType(InAssemblyLoadContextId, containingTypeName)?.GetFields(BindingFlags.Static | BindingFlags.NonPublic).ToDictionary(field => field.Name);
						containers.Add(containingTypeName, fields);
					}

					if (fields == null)
					{
						ManagedHost.LogMessage($"Cannot register internal call '{name}', failed to type '{containingTypeName}'.", MessageLevel.Error);
						continue;
					}

					if (!fields.TryGetValue(fieldName, out FieldInfo? field))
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