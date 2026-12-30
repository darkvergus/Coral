using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Coral.Managed.Interop
{
	[StructLayout(LayoutKind.Sequential, Size=32, Pack=8)]
	public struct NativeArray<T> : IDisposable, IEnumerable<T>
	{
		private long m_NativeArrayAddress;
		private long m_ArrayHandleAddress;
		private int m_NativeLength;

		private Bool32 m_IsDisposed;

		private IntPtr m_NativeArray
		{
			readonly get => (IntPtr)m_NativeArrayAddress;
			set => m_NativeArrayAddress = value;
		}

		private IntPtr m_ArrayHandle
		{
			readonly get => (IntPtr)m_ArrayHandleAddress;
			set => m_ArrayHandleAddress = value;
		}

		public int Length => m_NativeLength;

		public NativeArray(int InLength)
		{
			m_NativeArray = Marshal.AllocHGlobal(InLength * Marshal.SizeOf<T>());
			m_NativeLength = InLength;
		}

		public NativeArray([DisallowNull] T?[] InValues)
		{
			m_NativeArray = Marshal.AllocHGlobal(InValues.Length * Marshal.SizeOf<T>());
			m_NativeLength = InValues.Length;

			for (int i = 0; i < m_NativeLength; i++)
			{
				T? elem = InValues[i];

				if (elem == null)
				{
					continue;
				}

				Marshal.StructureToPtr(elem, IntPtr.Add(m_NativeArray, i * Marshal.SizeOf<T>()), false);
			}
		}

		public NativeArray(IntPtr InArray, IntPtr InHandle, int InLength)
		{
			m_NativeArray = InArray;
			m_ArrayHandle = InHandle;
			m_NativeLength = InLength;
		}

		public T[] ToArray()
		{
			Span<T> data = Span<T>.Empty;

			if (m_NativeArray != IntPtr.Zero && m_NativeLength > 0)
			{
				unsafe { data = new(m_NativeArray.ToPointer(), m_NativeLength); }
			}

			return [.. data];
		}

		public Span<T> ToSpan()
		{
			unsafe { return new(m_NativeArray.ToPointer(), m_NativeLength); }
		}

		public ReadOnlySpan<T> ToReadOnlySpan() => ToSpan();

		public void Dispose()
		{
			if (!m_IsDisposed && m_ArrayHandle == IntPtr.Zero)
			{
				Marshal.FreeHGlobal(m_NativeArray);
				m_IsDisposed = true;
			}

			GC.SuppressFinalize(this);
		}

		public IEnumerator<T> GetEnumerator() => new NativeArrayEnumerator<T>(ToArray());
		IEnumerator IEnumerable.GetEnumerator() => new NativeArrayEnumerator<T>(ToArray());

		public T? this[int InIndex]
		{
			get
			{
				if (typeof(T).IsEnum)
				{
					return (T)Marshalling.MarshalEnum(
						IntPtr.Add(m_NativeArray, InIndex * Marshal.SizeOf(Enum.GetUnderlyingType(typeof(T)))), typeof(T));
				}
				return Marshal.PtrToStructure<T>(IntPtr.Add(m_NativeArray, InIndex * Marshal.SizeOf<T>()));	
			}
			set
			{
				if (typeof(T).IsEnum)
				{
					Marshal.StructureToPtr<T>(value!, IntPtr.Add(m_NativeArray, InIndex * Marshal.SizeOf(Enum.GetUnderlyingType(typeof(T)))), false);
				}
				else
				{
					Marshal.StructureToPtr<T>(value!, IntPtr.Add(m_NativeArray, InIndex * Marshal.SizeOf<T>()), false);
				}	
			}
		}

		public static NativeArray<T> Map(T[] array)
		{
			GCHandle handle = GCHandle.Alloc(array, GCHandleType.Pinned);
			return new(handle.AddrOfPinnedObject(), GCHandle.ToIntPtr(handle), array.Length);
		}

		public static void Unmap(ref NativeArray<T> array)
		{
			GCHandle.FromIntPtr(array.m_ArrayHandle).Free();
			array.m_NativeArray = IntPtr.Zero;
			array.m_ArrayHandle = IntPtr.Zero;
			array.m_NativeLength = 0;
		}

		public static implicit operator T[](NativeArray<T> InArray) => [.. InArray];
		public static implicit operator NativeArray<T>(T[] InArray) => new(InArray);

	}
}