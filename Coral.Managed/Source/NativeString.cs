using System;
using System.Runtime.InteropServices;

namespace Coral.Managed.Interop
{
	[StructLayout(LayoutKind.Sequential, Size=16, Pack=8)]
	public struct NativeString : IDisposable
	{
		private long m_NativeStringAddress;
		private Bool32 m_IsDisposed;

		internal IntPtr m_NativeString
		{
			readonly get => (IntPtr)m_NativeStringAddress;
			set => m_NativeStringAddress = value;
		}

		public void Dispose()
		{
			if (!m_IsDisposed)
			{
				if (m_NativeString != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(m_NativeString);
					m_NativeString = IntPtr.Zero;
				}

				m_IsDisposed = true;
			}

			// TODO(Emily): Do we want to be doing this?
			GC.SuppressFinalize(this);
		}

		public override string? ToString() => this;

		public static NativeString Null() => new(){ m_NativeString = IntPtr.Zero };

		public static implicit operator NativeString(string? InString) => new(){ m_NativeString = Marshal.StringToCoTaskMemAuto(InString) };
		public static implicit operator string?(NativeString InString) => Marshal.PtrToStringAuto(InString.m_NativeString);
	}
}