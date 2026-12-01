#pragma once

#include "Coral/Core.hpp"
#include "Coral/StableVector.hpp"

#include <unordered_map>

namespace Coral {
	class Type;

	class TypeCache
	{
	public:
		static TypeCache& Get();

		Type* CacheType(Type&& InType);
		Type* GetTypeByID(TypeId InTypeID) const;
		void Clear();

	private:
		StableVector<Type> m_Types;
		std::unordered_map<TypeId, Type*> m_IDCache;
	};

}
