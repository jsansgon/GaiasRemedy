using UnityEngine;

namespace GaiasRemedy
{
    public class QuestSystem : MonoBehaviour
    {
        [SerializeField] private ItemData herbs;
        [SerializeField] private ItemData herbalTea;
        [SerializeField] private ItemData sickle;

        private GameManager manager;

        public QuestState RosemaryQuest => manager.State.rosemaryQuest;
        public ItemData HerbalTea => herbalTea;
        public ItemData Herbs => herbs;

        private void Awake()
        {
            manager = GetComponent<GameManager>();
        }

        public void SetRosemaryQuest(QuestState state)
        {
            if (manager.State.rosemaryQuest == state)
                return;

            manager.State.rosemaryQuest = state;
            GameEvents.RaiseQuestStateChanged(state);
        }

        public string RosemaryDialogueKey(NPCState npcState)
        {
            if (npcState != NPCState.Absent && RosemaryQuest == QuestState.Requested && manager.Inventory.Has(herbalTea))
                return "sick_receive_tea";

            switch (npcState)
            {
                case NPCState.Sick:
                    switch (RosemaryQuest)
                    {
                        case QuestState.NotStarted:
                            return "sick_request";
                        case QuestState.Requested:
                            return manager.Inventory.Has(herbalTea) ? "sick_receive_tea" : "sick_waiting";
                        default:
                            return manager.HasFlag(Flags.HeartleafPlanted) ? "sick_hopeful" : "sick_thanks";
                    }
                case NPCState.Recovered:
                    return "recovered";
                default:
                    return "healthy";
            }
        }

        public void OnRosemaryDialogueFinished(string key)
        {
            if (key == "sick_request")
            {
                manager.Inventory.Add(herbs);
                SetRosemaryQuest(QuestState.Requested);
                manager.ShowThought(herbs.pickupThought);
            }
            else if (key == "sick_receive_tea" && manager.Inventory.Has(herbalTea))
            {
                manager.Inventory.Remove(herbalTea);
                manager.Inventory.Add(sickle);
                SetRosemaryQuest(QuestState.Completed);
                manager.ShowThought(sickle.pickupThought);
            }
        }

        public bool RosemaryHasQuestFor(NPCState npcState) => npcState == NPCState.Sick && RosemaryQuest == QuestState.NotStarted;

        public bool CanBrewTea => manager.Inventory.Has(herbs) && !manager.Inventory.Has(herbalTea);

        public void BrewTea()
        {
            if (!CanBrewTea)
                return;

            manager.Inventory.Remove(herbs);
            manager.Inventory.Add(herbalTea);
            manager.ShowThought(herbalTea.pickupThought);
        }
    }
}
