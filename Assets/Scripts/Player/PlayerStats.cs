using System;
using UnityEngine;

namespace Player
{
    public class PlayerStats : MonoBehaviour
    {
        private float _currentHealth;
        private float _currentShield;

        private readonly Stat[] _stats = new Stat[Enum.GetNames(typeof(StatType)).Length];

        public float Get(StatType stat)
        {
            return _stats[(int)stat].Value;
        }
    }
}