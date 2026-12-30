using System.Runtime.InteropServices;

namespace Coral.Managed.Interop
{
	[StructLayout(LayoutKind.Sequential)]
	public struct Bool32
	{
		public uint Value;

		public static implicit operator Bool32(bool InValue) => new() { Value = InValue ? 1u : 0u };
		public static implicit operator bool(Bool32 InBool32) => InBool32.Value > 0;
	}
}