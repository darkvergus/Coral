using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Coral.Managed.Interop
{
	public static class ArrayStorage
	{
		private static Dictionary<int, GCHandle> s_FieldArrays = new();

		public static bool HasFieldArray(object? InTarget, MemberInfo? InArrayMemberInfo)
		{
			if (InArrayMemberInfo == null)
			{
				return false;
			}

			int arrayId = InArrayMemberInfo.GetHashCode();
			arrayId += InTarget?.GetHashCode() ?? 0;
			return s_FieldArrays.ContainsKey(arrayId);
		}

		public static GCHandle? GetFieldArray(object? InTarget, object? InValue, MemberInfo? InArrayMemberInfo)
		{
			if (InArrayMemberInfo == null)
			{
				return null;
			}

			int arrayId = InArrayMemberInfo.GetHashCode();
			arrayId += InTarget?.GetHashCode() ?? 0;

			if (s_FieldArrays.TryGetValue(arrayId, out GCHandle arrayHandle))
			{
				if (ReferenceEquals(arrayHandle.Target, InValue))
				{
					return arrayHandle;
				}

				arrayHandle.Free();
				s_FieldArrays.Remove(arrayId);
			}

			if (InValue is not Array arrayObject)
			{
				return null;
			}

			arrayHandle = GCHandle.Alloc(arrayObject, GCHandleType.Pinned);
			s_FieldArrays.Add(arrayId, arrayHandle);
			return arrayHandle;
		}
	}
}