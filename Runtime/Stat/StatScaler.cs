using System;

namespace LLib
{
    public class StatScaler : IDisposable
    {
        private readonly Stat _origin;
        private readonly Stat _target;
        private readonly float _value;
        private readonly StatModType _modType;
        private bool _isDisposed;

        public StatScaler(Stat origin, Stat target, float value, StatModType modType)
        {
            _origin = origin;
            _target = target;
            _value = value;
            _modType = modType;

            _origin.OnValueChanged += OnOriginChanged;

            Apply();
        }

        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;
            _origin.OnValueChanged -= OnOriginChanged;
            _target.RemoveAllFromSource(this);
        }
        
        public float Preview(float originDelta = 1f)
        {
            var temp = new Stat(_target.BaseValue);

            foreach (var mod in _target.Modifiers)
            {
                if (mod.Source != this)
                {
                    temp.AddModifier(mod);
                }
            }

            temp.AddModifier(new StatModifier((_origin.Value + originDelta) * _value, _modType, this));

            return temp.Value;
        }

        private void OnOriginChanged(float value)
        {
            Apply();
        }

        private void Apply()
        {
            _target.RemoveAllFromSource(this);
            _target.AddModifier(new StatModifier(_origin.Value * _value, _modType, this));
        }
    }
}