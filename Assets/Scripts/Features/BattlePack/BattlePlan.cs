using System;
using System.Collections.Generic;
using Configs;
using Features.QuickTalkPack.Data;
using Features.StoryTalkPack.Data;
using UnityEngine;

namespace Features.BattlePack
{
    [CreateAssetMenu(fileName = "BattlePlan", menuName = "Plan/Battle Plan", order = 6)]
    public class BattlePlan : ScriptableObject
    {
        [SerializeField] private EnemyConfigSo enemyConfig;
        [SerializeField] private List<BattleTileData> units = new()
        {
            new BattleTileData
            {
                q = 0,
                r = 0,
                moveCost = 1,
                blocked = false,
                unitConfig = null
            }
        };
        [SerializeField] private List<ControlPointTileData> controlpoints = new();
        [SerializeField] private List<QuickTalkSet> quickTalks = new();
        [SerializeField] private List<UnitConfig> controlPointSpawnUnits = new();

        [SerializeField, Range(-5, 5)] private int baseCoordQ;
        [SerializeField, Range(-5, 5)] private int baseCoordR;
        [SerializeField] private UnitConfig baseConfig;

        [SerializeField, Min(0)] private int manaReward;
        
        public EnemyConfigSo EnemyConfig => enemyConfig;
        public IReadOnlyList<BattleTileData> Units => units;
        public IReadOnlyList<ControlPointTileData> ControlPoints => controlpoints;
        public IReadOnlyList<QuickTalkSet> QuickTalks => quickTalks;
        public List<UnitConfig> ControlPointSpawnUnits => controlPointSpawnUnits;
        
        public int BaseCoordQ => baseCoordQ;
        public int BaseCoordR => baseCoordR;
        public UnitConfig BaseConfig => baseConfig;
        
        public int ManaReward => manaReward;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (enemyConfig == null)
                Debug.LogWarning($"{name}: EnemyConfig не задан", this);

            if (baseConfig == null)
                Debug.LogWarning($"{name}: BaseConfig не задан", this);

            for (var i = 0; i < units.Count; i++)
                if (units[i].unitConfig == null)
                    Debug.LogWarning($"{name}: units[{i}] без unitConfig", this);

            for (var i = 0; i < controlpoints.Count; i++)
                if (controlpoints[i].config.prefab == null)
                    Debug.LogWarning($"{name}: controlPoint[{i}] без prefab", this);

            for (var i = 0; i < controlPointSpawnUnits.Count; i++)
                if (controlPointSpawnUnits[i] == null)
                    Debug.LogWarning($"{name}: controlPointSpawnUnits[{i}] пуст", this);

            for (var i = 0; i < quickTalks.Count; i++)
                if (quickTalks[i] == null)
                    Debug.LogWarning($"{name}: quickTalks[{i}] пуст", this);
        }
#endif
    }
    
    [Serializable]
    public struct BattleTileData
    {
        [Range(-10, 10)] public int q;
        [Range(-10, 10)] public int r;
        [Min(1)] public int moveCost;
        public bool blocked; // если это препятствие
        public UnitConfig unitConfig; // может быть пустым
    }

    [Serializable]
    public struct ControlPointTileData
    {
        [Range(-10, 10)] public int q;
        [Range(-10, 10)] public int r;
        public ControlPointConfig config;
    }
    
    [Serializable]
    public struct ControlPointConfig
    {
        public GameObject prefab;
    }
    
    
}
