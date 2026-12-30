using Coral.Managed.Interop;
using System;
using System.Runtime.InteropServices;

namespace Coral.Managed;

internal static class ManagedHost
{
	private static unsafe delegate* unmanaged<NativeString, void> s_ExceptionCallback;

	private static unsafe delegate* unmanaged<NativeString, MessageLevel, void> s_MessageCallback;

	[UnmanagedCallersOnly]
	private static unsafe void Initialize(delegate* unmanaged<NativeString, MessageLevel, void> InMessageCallback, delegate* unmanaged<NativeString, void> InExceptionCallback)
	{
		s_MessageCallback = InMessageCallback;
		s_ExceptionCallback = InExceptionCallback;
	}

	internal static void LogMessage(string InMessage, MessageLevel InLevel)
	{
		unsafe
		{
			using NativeString message = InMessage;
			s_MessageCallback(message, InLevel);
		}
	}

	internal static void HandleException(Exception InException)
	{
		unsafe
		{
			if (s_ExceptionCallback == null)
			{
				return;
			}

			using NativeString message = InException.ToString();
			s_ExceptionCallback(message);
		}
	}

}
