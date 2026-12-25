using System;
using System.Collections.Generic;

namespace LLib
{
    public class StatContainer<TType> where TType : struct, Enum
    {
        private readonly Dictionary<TType, Stat> _stats = new();

        public IReadOnlyDictionary<TType, Stat> Stats => _stats;

        public event Action<TType, float> OnStatChanged;
        

        public Stat Register(TType type, float baseValue = 0)
        {
            if (_stats.TryGetValue(type, out var existing))
            {
                return existing;
            }

            var stat = new Stat(baseValue);
            stat.OnValueChanged += value =>
            {
                OnStatChanged?.Invoke(type, value);
            };
            
            _stats[type] = stat;
            return stat;
        }

        public bool IsRegistered(TType type)
        {
            return _stats.ContainsKey(type);
        }

        public Stat Get(TType type)
        {
            if (_stats.TryGetValue(type, out var stat))
            {
                return stat;
            }

            throw new KeyNotFoundException($"StatType '{type}'이(가) 등록되어 있지 않습니다.");
        }

        public bool TryGet(TType type, out Stat stat)
        {
            return _stats.TryGetValue(type, out stat);
        }

        public float GetValue(TType type)
        {
            return Get(type).Value;
        }

        public float GetValueOrDefault(TType type, float defaultValue = 0)
        {
            if (_stats.TryGetValue(type, out var stat))
            {
                return stat.Value;
            }

            return defaultValue;
        }

        public void SetBaseValue(TType type, float value)
        {
            Get(type).SetBaseValue(value);
        }

        public void AddBaseValue(TType type, float value)
        {
            Get(type).AddBaseValue(value);
        }

        public void AddModifier(TType type, StatModifier modifier)
        {
            Get(type).AddModifier(modifier);
        }

        public bool RemoveModifier(TType type, Guid modifierId)
        {
            return Get(type).RemoveModifier(modifierId);
        }

        public void RemoveAllFromSource(object source)
        {
            foreach (var stat in _stats.Values)
            {
                stat.RemoveAllFromSource(source);
            }
        }
    }
}