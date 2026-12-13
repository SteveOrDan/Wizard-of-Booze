using System.Collections.Generic;

namespace Player
{
    public class Stat
    {
        private float _base;
        private readonly List<(object source, float flat, float percent)> _mods = new();

        public float Value { get; private set; }

        public Stat(float baseValue)
        {
            _base = baseValue;
            
            Recalculate();
        }

        public void SetBase(float v)
        {
            _base = v;
            Recalculate();
        }

        public void Add(object source, float flat, float percent)
        {
            _mods.Add((source, flat, percent));
            Recalculate();
        }

        public void RemoveAllFrom(object source)
        {
            _mods.RemoveAll(m => m.source == source);
            Recalculate();
        }

        void Recalculate()
        {
            float flat = 0;
            float percent = 0;
            
            foreach (var m in _mods)
            {
                flat += m.flat;
                percent += m.percent;
            }

            Value = _base * (1 + percent) + flat;
        }
    }
}