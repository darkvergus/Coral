#include "Coral/Assembly.hpp"
#include "Coral/HostInstance.hpp"
#include "Coral/StringHelper.hpp"

#include "CoralManagedFunctions.hpp"
#include "Verify.hpp"

namespace Coral {

	void ManagedAssembly::AddInternalCall(std::string_view InClassName, std::string_view InVariableName, void* InFunctionPtr)
	{
		CORAL_VERIFY(InFunctionPtr != nullptr);

		std::string assemblyQualifiedName(InClassName);
		assemblyQualifiedName += "+";
		assemblyQualifiedName += InVariableName;
		assemblyQualifiedName += ", ";
		assemblyQualifiedName += m_Name;

		const auto& name = m_InternalCallNameStorage.emplace_back(StringHelper::ConvertUtf8ToWide(assemblyQualifiedName));

		InternalCall internalCall;
		// TODO(Emily): This would require proper conversion from UTF8 to native UC encoding.
		internalCall.Name = name.c_str();
		internalCall.NativeFunctionPtr = InFunctionPtr;
		m_InternalCalls.emplace_back(internalCall);
	}

	void ManagedAssembly::UploadInternalCalls()
	{
		s_ManagedFunctions.SetInternalCallsFptr(m_OwnerContextId, m_InternalCalls.data(), static_cast<int32_t>(m_InternalCalls.size()));
	}

	static Type s_NullType;

	Type& ManagedAssembly::GetLocalType(std::string_view InClassName) const
	{
		auto it = m_LocalTypeNameCache.find(std::string(InClassName));
		return it == m_LocalTypeNameCache.end() ? s_NullType : *it->second;
	}

	Type& ManagedAssembly::GetLocalType(TypeId InClassId) const
	{
		auto it = m_LocalTypeIdCache.find(InClassId);
		return it == m_LocalTypeIdCache.end() ? s_NullType : *it->second;
	}

	const std::vector<Type>& ManagedAssembly::GetLocalTypes() const
	{
		return m_LocalTypes;
	}

	void ManagedAssembly::LoadNameAndTypes()
	{
		auto assemblyName = s_ManagedFunctions.GetAssemblyNameFptr(m_OwnerContextId, m_AssemblyId);
		m_Name = assemblyName;
		String::Free(assemblyName);

		int32_t typeCount = 0;
		s_ManagedFunctions.GetAssemblyTypesFptr(m_OwnerContextId, m_AssemblyId, nullptr, &typeCount);

		std::vector<TypeId> typeIds(static_cast<size_t>(typeCount));
		s_ManagedFunctions.GetAssemblyTypesFptr(m_OwnerContextId, m_AssemblyId, typeIds.data(), &typeCount);

		m_LocalTypes.reserve(typeIds.size());
		m_LocalTypeIdCache.reserve(typeIds.size());
		m_LocalTypeNameCache.reserve(typeIds.size());
		for (auto typeId : typeIds)
		{
			Type& type = m_LocalTypes.emplace_back();
			type.m_Id = typeId;
			m_LocalTypeIdCache[typeId] = &type;

			String fullName = type.GetFullName();
			if (fullName.Data() != nullptr)
				m_LocalTypeNameCache[fullName] = &type;
			String::Free(fullName);
		}
	}

	ManagedAssembly& AssemblyLoadContext::LoadAssembly(std::string_view InFilePath)
	{
		auto filepath = String::New(InFilePath);

		auto[idx, result] = m_LoadedAssemblies.EmplaceBack();
		result.m_Host = m_Host;
		result.m_AssemblyId = s_ManagedFunctions.LoadAssemblyFptr(m_ContextId, filepath);
		result.m_OwnerContextId = m_ContextId;
		result.m_LoadStatus = s_ManagedFunctions.GetLastLoadStatusFptr();

		if (result.m_LoadStatus == AssemblyLoadStatus::Success)
			result.LoadNameAndTypes();

		String::Free(filepath);

		return result;
	}

	ManagedAssembly& AssemblyLoadContext::LoadAssemblyFromMemory(const std::byte* data, int64_t dataLength)
	{
		auto [idx, result] = m_LoadedAssemblies.EmplaceBack();
		result.m_Host = m_Host;
		result.m_AssemblyId = s_ManagedFunctions.LoadAssemblyFromMemoryFptr(m_ContextId, data, dataLength);
		result.m_OwnerContextId = m_ContextId;
		result.m_LoadStatus = s_ManagedFunctions.GetLastLoadStatusFptr();

		if (result.m_LoadStatus == AssemblyLoadStatus::Success)
			result.LoadNameAndTypes();

		return result;
	}

}
