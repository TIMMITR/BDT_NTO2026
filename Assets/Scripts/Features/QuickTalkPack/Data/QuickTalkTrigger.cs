namespace Features.QuickTalkPack.Data
{
    public enum QuickTalkTrigger
    {
        BattleStarted,
        MultiKill,
        HeroDied,
        EnemyKilled,
        PointCaptured,
        VireteHeal, // должен сказать что поможет и как поможет
        VireteDamage,
        VireteBored,
        HpBaseLowUnitSpawn,// когда у базы мало хп то спавн новых юнитов
        HpBaseLowPowerUp, // когда у базы мало хп усиление юнитов
        HpUnitLow, // когда у общее хп врагов опускатся ниже масимального / 2 то усиление юнитов
        PlayerPoints // когда игрок захватил все точки - усиление врагов
    }
}
