#pragma once

#include <iostream>

#include <cstring>
#include <string>

#include <vector>
#include <array>
#include <unordered_map>
#include <unordered_set>
#include <map>
#include <optional>
#include <set>

#ifdef _WIN32
	#ifndef NOMINMAX
		#define NOMINMAX
	#endif
	#include <Windows.h>
#endif

#include <filesystem>

#include <functional>

#include <utility>

// HostFXR / CoreCLR
#ifndef __EMSCRIPTEN__
#include <nethost.h>
#include <coreclr_delegates.h>
#include <hostfxr.h>
#endif
