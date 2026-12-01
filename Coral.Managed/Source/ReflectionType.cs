using System;
using System.Runtime.InteropServices;

namespace Coral.Managed.Interop
{
	[StructLayout(LayoutKind.Explicit, Size=4)]
	public struct ReflectionType(int inTypeId)
	{
		[FieldOffset(0)] private readonly int m_TypeId = inTypeId;

		public int ID => m_TypeId;

		public static implicit operator ReflectionType(Type? InType) => new(TypeInterface.s_CachedTypes.Add(InType));

	}
}