using System;
using System.Runtime.InteropServices;

namespace Coral.Managed.Interop;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public readonly struct InternalCall
{
	private readonly IntPtr m_NamePtr;
	public readonly IntPtr NativeFunctionPtr;

	public string? Name => Marshal.PtrToStringAuto(m_NamePtr);
}