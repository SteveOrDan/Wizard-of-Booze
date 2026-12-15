using System;
using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class PlayerStats : MonoBehaviour
    {
        private float _currentHealth;
        private float _currentShield;

        private readonly Stat[] _stats = new Stat[Enum.GetNames(typeof(StatType)).Length];

        [SerializeField] private CharacterScrObj characterScrObj;

        private void Awake()
        {
            SetStats(characterScrObj.Stats);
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

        public float Get(StatType stat)
        {
            return _stats[(int)stat].Value;
        }

        public void TakeDamage(float amount)
        {
            _currentHealth -= amount;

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