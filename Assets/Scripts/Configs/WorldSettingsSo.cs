using System;
using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Configs
{
    [CreateAssetMenu(fileName = "WorldSettings", menuName = "Configs/New World Settings", order = 2)]
    public class WorldSettingsSo : ScriptableObject
    {
        public string gameSceneName = "GameScene";
        
        public int playerMaxMana = 10; // todo вынести в levelPlan
        
        public int gridRadius = 5;
        public float cellRadius = 0.25f;
        public int defaultMoveCost = 1;


        [Header("Dialogue")]
        public float dialogueCharsPerSecond = 60f;
        public int voiceCharacterInterval = 3;
        public float dialogueStayTime = 3f;
        public float quickTalkGlobalCooldownSeconds = 15f;
        public float quickTalkCandidateTtlSeconds = 5f;

        public Vector2 rotationSpeedModifier = new(0.8f, 1.25f);
        public bool randomInitialRotation = true;
        public bool randomRotationDirection;

        public Vector2 bobbingAmplitudeBonus = new(0.0f, 0.25f);
        public Vector2 bobbingSpeedModifier = new(0.85f, 1.15f);
        public bool randomizeBobbingPhase = true;
        
        [Header("Unit Movement")]
        public List<AnimationData> moveDataList = new() { new AnimationData() };

        [Header("Unit Spawn")]
        public SpawnAnimationData spawnAnimation = new();

        [Header("Color")]
        public ColorData colorData;

        [Header("Unit Flash")]
        public Color unitHitColor = Color.red;
        public Color unitHealColor = Color.green;
        [Min(0.01f)] public float unitFlashDuration = 0.15f;

        [Header("Control Point")]
        public Color controlPointFreeColor = Color.gray;
        public Color controlPointPlayerColor = Color.green;
        public Color controlPointEnemyColor = Color.red;

        public int cardsManaCost = 2;
        public int hourglassManaCost = 4;
        public int vireteManaCost = 6;
        public int vireteDamage = 2;
        public int vireteHealing = 2;
        
        public float audioPitchVariation = 0.05f;
    }

    [Serializable]
    public class AnimationData
    {
        [Min(0.01f)] public float moveDuration = 0.3f;
        public float arcHeight = 1.5f;
        public float rotateSpeed = 360f;
        public Ease moveEase = Ease.InOutQuart;
        public Ease rotateEase = Ease.InOutSine;
        public Ease slideEase = Ease.OutQuad;
    }

    [Serializable]
    public class SpawnAnimationData
    {
        public Vector2 playerFlyDirection = new(0f, -1f); // базовое направление прилёта юнитов игрока (XZ)
        public Vector2 enemyFlyDirection = new(0f, 1f); // базовое направление прилёта юнитов колдуна (XZ)
        [Range(0f, 180f)] public float directionSpread = 180f; // случайный разброс угла прилёта (±); 180 — со всего круга
        public float distance = 0.8f; // горизонтальный сдвиг точки старта от клетки
        public float height = 3f; // высота, с которой юнит падает на клетку
        [Min(0.01f)] public float duration = 0.6f;
        public float staggerDelay = 0.06f; // задержка между юнитами в одной пачке
        public Ease ease = Ease.OutCubic; // плавность горизонтального движения
        public Ease dropEase = Ease.InQuad; // плавность падения по вертикали (InQuad — разгон вниз)
    }

    [Serializable]
    public struct ColorData
    {
        public Color clickedColor;
        public Color chosenColor;
        public Color pathColor;
        public Color attackColor;
        public Color rangeColor;
    }
}