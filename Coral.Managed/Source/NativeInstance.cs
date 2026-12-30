using System;
using System.Runtime.InteropServices;

namespace Coral.Managed.Interop
{
	[StructLayout(LayoutKind.Sequential, Size=16, Pack=8)]
	public struct NativeInstance<T> : IDisposable
	{
		private long m_HandleAddress;
		private readonly long m_Unused;

		private IntPtr m_Handle
		{
			readonly get => (IntPtr)m_HandleAddress;
			set => m_HandleAddress = value;
		}

		private NativeInstance(IntPtr handle)
		{
			m_Handle = handle;
			m_Unused = 0;
		}

		public void Dispose()
		{
			if (m_Handle != IntPtr.Zero)
			{
				GCHandle handle = GCHandle.FromIntPtr(m_Handle);
#if DEBUG
			Type? type = handle.Target?.GetType();
			if (type is not null)
			{
				AssemblyLoader.DeregisterHandle(type.Assembly, handle);
			}
#endif
				handle.Free();
				m_Handle = IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}

		public T? Get()
		{
			if (m_Handle == IntPtr.Zero)
			{
				return default;
			}

			GCHandle handle = GCHandle.FromIntPtr(m_Handle);

			if (!(handle.Target is T))
			{
				return default;
			}

			return (T)handle.Target;
		}

		public static implicit operator NativeInstance<T>(T instance)
		{
			return new(GCHandle.ToIntPtr(GCHandle.Alloc(instance, GCHandleType.Normal)));
		}

		public static implicit operator T?(NativeInstance<T> InInstance)
		{
			return InInstance.Get();
		}
	}
}