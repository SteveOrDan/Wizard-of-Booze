using System;
using System.Collections.Generic;
using Spells;
using UnityEngine;
using UnityEngine.UI;

namespace Player
{
    public class PlayerStats : MonoBehaviour, IDamageable
    {
        [SerializeField] private Slider healthBar;
        
        private float _currentHealth;
        private float _currentShield;

        private readonly Stat[] _stats = new Stat[Enum.GetNames(typeof(StatType)).Length];

        [SerializeField] private CharacterScrObj characterScrObj;
        
        private readonly Dictionary<object, ActiveBuff> _activeBuffs = new();
        private readonly List<object> _expired = new();

        public event Action<ActiveBuff> BuffAdded;
        public event Action<ActiveBuff> BuffRemoved;

        private void Awake()
        {
            SetStats(characterScrObj.Stats);
        }
        
        private void Update()
        {
            // Drop expired stacks
            _expired.Clear();
            
            foreach (var (source, active) in _activeBuffs)
            {
                int stacksBefore = active.Stacks;
                
                while (active.Stacks > 0 && active.EndTimes.Peek() <= Time.time)
                    active.EndTimes.Dequeue();
                
                if (active.Stacks == 0)
                    _expired.Add(source);
                else if (active.Stacks != stacksBefore)
                    RefreshBuff(source, active);
            }
            
            foreach (var source in _expired)
            {
                RemoveBuff(source);
            }
            
            // Handle runtime stats
            float regen = Get(StatType.HpRegen);
            if (regen > 0f && _currentHealth < Get(StatType.MaxHealth))
            {
                _currentHealth = Mathf.Min(_currentHealth + regen * Time.deltaTime, Get(StatType.MaxHealth));
                healthBar.value = _currentHealth;
            }
        }
        
        private void SetStats(List<StatEntry> stats)
        {
            // Set default stats
            for (int i = 0; i < _stats.Length; i++)
            {
                _stats[i] = new Stat(DefaultValue((StatType)i));
            }

            // Set per character stats from character scr obj
            foreach (var statEntry in stats)
            {
                _stats[(int)statEntry.statType] = new Stat(statEntry.value);
            }

            _currentHealth = Get(StatType.MaxHealth);
            _currentShield = Get(StatType.MaxShield);
            
            healthBar.maxValue = _currentHealth;
            healthBar.value = _currentHealth;
        }
        
        private static float DefaultValue(StatType stat) => stat switch
        {
            StatType.MaxHealth => 100f,
            StatType.CriticalDamage => 1.5f,

            // Multipliers
            StatType.Attack or
            StatType.AttackSpeed or
            StatType.ProjectileSpeed or
            StatType.MovementSpeed or
            StatType.Duration or
            StatType.Size or
            StatType.Knockback or
            StatType.Difficulty or
            StatType.PickupRange or
            StatType.XpGain or
            StatType.GoldGain or
            StatType.PowerUpMultiplier => 1f,

            // Flat amounts and chances
            StatType.HpRegen or
            StatType.MaxShield or
            StatType.Armor or
            StatType.Evasion or
            StatType.LifeSteal or
            StatType.Thorns or
            StatType.CriticalChance or
            StatType.ProjectileCount or
            StatType.ProjectileBounces or
            StatType.Luck or
            StatType.EliteSpawnIncrease or
            StatType.PowerUpDropChance => 0f,

            _ => throw new ArgumentOutOfRangeException(nameof(stat), stat, "Stat has no default value")
        };
        
        public void ApplyBuff(object source, StatsBuff buff, float duration)
        {
            bool isNew = !_activeBuffs.TryGetValue(source, out var active);
            if (isNew)
            {
                active = new ActiveBuff
                {
                    Buff = buff,
                    Duration = duration
                };
                _activeBuffs[source] = active;
            }
            
            int maxStacks = buff.isStackable ? Mathf.Max(1, buff.maxStacks) : 1;
            if (active.Stacks >= maxStacks)
                active.EndTimes.Dequeue();
            
            active.EndTimes.Enqueue(duration > 0f ? Time.time + duration : float.PositiveInfinity);
            RefreshBuff(source, active);
            
            if (isNew)
                BuffAdded?.Invoke(active);
        }
        
        // Replaces this source's modifiers with one modifier per stat, scaled by the stack count
        private void RefreshBuff(object source, ActiveBuff active)
        {
            foreach (var value in active.Buff.statBuffValues)
                _stats[(int)value.statType].RemoveAllFrom(source);
            
            foreach (var value in active.Buff.statBuffValues)
                _stats[(int)value.statType].Add(source, value.flat * active.Stacks, value.percent * active.Stacks);
        }
        
        private void RemoveBuff(object source)
        {
            foreach (var stat in _stats)
                stat.RemoveAllFrom(source);
            
            BuffRemoved?.Invoke(_activeBuffs[source]);
            _activeBuffs.Remove(source);
        }
        
        public float Get(StatType stat)
        {
            return _stats[(int)stat].Value;
        }
        
        public void TakeDamage(float amount)
        {
            _currentHealth -= amount;
            healthBar.value = _currentHealth;
            
            if (_currentHealth <= 0)
            {
                Die();
            }
        }
        
        private void Die()
        {
            Debug.Log("You died!");
        }
    }
}