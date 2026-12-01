#include "TypeCache.hpp"
#include "Coral/Type.hpp"

namespace Coral {

	TypeCache& TypeCache::Get()
	{
		static TypeCache s_Instance;
		return s_Instance;
	}

	Type* TypeCache::CacheType(Type&& InType)
	{
		Type* type = &m_Types.Insert(std::move(InType)).second;
		m_IDCache[type->GetTypeId()] = type;
		return type;
	}

	Type* TypeCache::GetTypeByID(TypeId InTypeID) const
	{
		auto it = m_IDCache.find(InTypeID);
		return it != m_IDCache.end() ? it->second : nullptr;
	}

	void TypeCache::Clear()
	{
		m_Types.Clear();
		m_IDCache.clear();
	}

}
