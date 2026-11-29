using Configs;
using Features.StoryTalkPack.Data;
using Scellecs.Morpeh;

namespace Features.BattlePack
{
    public struct BattleComponent : IComponent
    {
        public BattlePlan battlePlan;
        public StoryTalk defeatStoryTalk;
        public StoryTalk endStoryTalk;
        public WarlockInteractData warlockData;
        public int currentBattleId; // todo возможно, стоит убрать

        public BattleComponent(BattlePlan battlePlan, StoryTalk defeatStoryTalk, StoryTalk endStoryTalk, WarlockInteractData warlockData,int currentBattleId)
        {
            this.battlePlan = battlePlan;
            this.defeatStoryTalk = defeatStoryTalk;
            this.endStoryTalk = endStoryTalk;
            this.warlockData = warlockData;
            this.currentBattleId = currentBattleId;
        }
    }
}