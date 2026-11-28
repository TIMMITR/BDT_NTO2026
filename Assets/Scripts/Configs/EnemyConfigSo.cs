using System;
using System.Collections.Generic;
using Features.QuickTalkPack.Data;
using UnityEngine;

namespace Configs
{
    [CreateAssetMenu(fileName = "EnemyConfig_", menuName = "Enemy/New Enemy Config")]
    public class EnemyConfigSo : ScriptableObject
    {
        [SerializeField] private float attackWeight; // todo убрать или оставить
        [SerializeField] private float attackReduceValue;
        [SerializeField] private float attackIncreaseValue;
        [SerializeField] private float captureWeight;
        [SerializeField] private float captureReduceValue;
        [SerializeField] private float captureIncreaseValue;
        [SerializeField] private float defenceWeight;
        [SerializeField] private float defenceReduceValue;
        [SerializeField] private float defenceIncreaseValue;
        [SerializeField] private int defenceRadius;
        
        public WarlockInteractData warlockInteract;
        
        public float AttackWeight => attackWeight;
        public float AttackReduceValue => attackReduceValue;
        public float AttackIncreaseValue => attackIncreaseValue;
        public float CaptureWeight => captureWeight;
        public float CaptureReduceValue => captureReduceValue;
        public float CaptureIncreaseValue => captureIncreaseValue;
        public float DefenceWeight => defenceWeight;
        public float DefenceReduceValue => defenceReduceValue;
        public float DefenceIncreaseValue => defenceIncreaseValue;
        public int DefenceRadius => defenceRadius;
    }
    
    [Serializable]
    public class WarlockInteractData
    {
        public bool hasBaseInteract; // если у базы < 50% хп => дает ей защиту
        public float baseHpMultiplier; // нужен для проверки процента оставшегося хп
        public int armorAmount;
        public int baseBuffDuration;
        public QuickTalkSet armorTalk;
 
        public bool hasSpawnInteract; // если у базы < 50% хп => спавнит юнитов вокруг нее
        public List<UnitConfig> spawnUnits = new();
        public QuickTalkSet spawnTalk;
 
        public bool hasPowerInteract; // если < 50% врагов => усиляет их
        public int empowerDamage;
        public int empowerHealth;
        public QuickTalkSet empowerTalk;
 
        public bool hasControlPointInteract; // если игрок захватил все точки => дает бафф урона юнитам
        public int capturedDamageBonus;
        public int capturedBuffDuration;
        public QuickTalkSet capturedTalk;
    }
}
