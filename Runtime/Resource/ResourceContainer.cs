using System;
using System.Collections.Generic;

namespace LLib
{
    public class ResourceContainer<TType> where TType : struct, Enum
    {
        private readonly Dictionary<TType, Resource> _resources = new();

        public IReadOnlyDictionary<TType, Resource> Resources => _resources;
        
        public event Action<TType, float, float> OnChanged;
        public event Action<TType> OnEmpty;
        public event Action<TType> OnFull;

        
        public Resource Register(TType type, Stat maxStat, float? initialCurrent = null)
        {
            if (_resources.TryGetValue(type, out var existing))
            {
                return existing;
            }

            var resource = new Resource(maxStat, initialCurrent);
            resource.OnChanged += (current, max) =>
            {
                OnChanged?.Invoke(type, current, max);
            };
            resource.OnEmpty += () =>
            {
                OnEmpty?.Invoke(type);
            };
            resource.OnFull += () =>
            {
                OnFull?.Invoke(type);
            };
            _resources[type] = resource;
            return resource;
        }

        public bool IsRegistered(TType type)
        {
            return _resources.ContainsKey(type);
        }

        public Resource Get(TType type)
        {
            if (_resources.TryGetValue(type, out var resource))
            {
                return resource;
            }

            throw new KeyNotFoundException($"ResourceType '{type}'이(가) 등록되어 있지 않습니다.");
        }

        public bool TryGet(TType type, out Resource resource)
        {
            return _resources.TryGetValue(type, out resource);
        }

        public float GetCurrent(TType type)
        {
            return Get(type).Current;
        }

        public float GetMax(TType type)
        {
            return Get(type).Max;
        }

        public void Modify(TType type, float delta)
        {
            Get(type).Modify(delta);
        }

        public void SetCurrent(TType type, float value)
        {
            Get(type).SetCurrent(value);
        }
    }
}