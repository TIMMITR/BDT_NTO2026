using System.Collections.Generic;
using Features.BattlePack;
using Features.StoryTalkPack.Data;
using UnityEngine;

namespace Features.GamePack
{
    [CreateAssetMenu(fileName = "GamePlan", menuName = "Plan/Game Plan", order = 5)]
    public class GamePlan : ScriptableObject
    {
        [SerializeField] private List<BattleSet> battleSets = new();
        
        public List<BattleSet> BattleSets => battleSets;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (battleSets.Count == 0)
                Debug.LogWarning($"{name}: battleSets пуст.", this);

            for (var i = 0; i < battleSets.Count; i++)
                if (battleSets[i].battlePlan == null)
                    Debug.LogWarning($"{name}: battleSets[{i}] без battlePlan.", this);
        }
#endif
    }

    [System.Serializable]
    public struct BattleSet 
    {
        public BattlePlan  battlePlan;
        public StoryTalk storyTalkAfterBattle;
        public StoryTalk storyTalkAfterDefeat;
    }
}