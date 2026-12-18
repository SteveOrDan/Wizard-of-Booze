using System.Collections.Generic;
using Player;
using UnityEngine;

namespace UI
{
    public class BuffsListUI : MonoBehaviour
    {
        [SerializeField] private PlayerStats playerStats;
        
        [SerializeField] private BuffUI buffUIPrefab;
        [SerializeField] private Transform buffParent;
        
        private readonly Dictionary<ActiveBuff, BuffUI> _buffUIs = new();

        private void OnEnable()
        {
            playerStats.BuffAdded += AddBuff;
            playerStats.BuffRemoved += RemoveBuff;
        }

        private void OnDisable()
        {
            playerStats.BuffAdded -= AddBuff;
            playerStats.BuffRemoved -= RemoveBuff;
        }
        
        private void AddBuff(ActiveBuff buff)
        {
            var ui = Instantiate(buffUIPrefab, buffParent);
            ui.SetUp(buff);
            _buffUIs[buff] = ui;
        }
        
        private void RemoveBuff(ActiveBuff buff)
        {
            Destroy(_buffUIs[buff].gameObject);
            _buffUIs.Remove(buff);
        }
    }
}