using System;
using System.Collections;
using System.Collections.Generic;

namespace Coral.Managed.Interop;

public sealed class NativeArrayEnumerator<T>(T[] elements) : IEnumerator<T>
{
	private int m_Index = -1;

	public bool MoveNext()
	{
		m_Index++;
		return m_Index < elements.Length;
	}

	void IEnumerator.Reset() => m_Index = -1;
	void IDisposable.Dispose()
	{
		m_Index = -1;
		GC.SuppressFinalize(this);
	}

	object IEnumerator.Current => Current!;

	public T Current => elements[m_Index];

}

// TODO(Emily): Transition to just using the automatic string marshalling for interop -- this type causes too many
//				Problems.