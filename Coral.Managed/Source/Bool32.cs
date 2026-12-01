using System.Runtime.InteropServices;

namespace Coral.Managed.Interop
{
	[StructLayout(LayoutKind.Explicit, Size=4)]
	public struct Bool32
	{
		[FieldOffset(0)] public uint Value;

		public static implicit operator Bool32(bool InValue) => new() { Value = InValue ? 1u : 0u };
		public static implicit operator bool(Bool32 InBool32) => InBool32.Value > 0;
	}
}