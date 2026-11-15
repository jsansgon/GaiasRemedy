using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GaiasRemedy
{
    public class EndingController : MonoBehaviour
    {
        [SerializeField] private List<EndingData> endings = new List<EndingData>();
        [SerializeField] private List<PlantData> remedyPlants = new List<PlantData>();
        [SerializeField] private float harmonyDelaySeconds = 3f;

        private GameManager manager;

        public bool EndingActive { get; private set; }

        private void Awake()
        {
            manager = GetComponent<GameManager>();
        }

        private void OnEnable()
        {
            GameEvents.FlagSet += OnFlagSet;
            GameEvents.PlantReturned += OnPlantReturned;
        }

        private void OnDisable()
        {
            GameEvents.FlagSet -= OnFlagSet;
            GameEvents.PlantReturned -= OnPlantReturned;
        }

        public EndingData Get(EndingType type)
        {
            foreach (EndingData ending in endings)
            {
                if (ending != null && ending.type == type)
                    return ending;
            }
            return null;
        }

        public bool CanBrewRemedy()
        {
            if (remedyPlants.Count == 0)
                return false;

            foreach (PlantData plant in remedyPlants)
            {
                if (!manager.Inventory.Has(plant))
                    return false;
            }
            return true;
        }

        public bool HarmonyReached => manager.HasFlag(Flags.HeartleafPlanted) && !manager.State.AnyPlantCollected();

        public void Trigger(EndingType type)
        {
            if (EndingActive)
                return;

            StopAllCoroutines();
            harmonyPending = false;
            EndingActive = true;
            GameEvents.RaiseEndingTriggered(type);
        }

        public void ResetEnding()
        {
            StopAllCoroutines();
            harmonyPending = false;
            EndingActive = false;
        }

        private void OnFlagSet(string flag) => CheckHarmony();

        private void OnPlantReturned(PlantData plant) => CheckHarmony();

        private bool harmonyPending;

        private void CheckHarmony()
        {
            if (EndingActive || harmonyPending || !HarmonyReached)
                return;

            harmonyPending = true;
            StartCoroutine(TriggerAfterDelay(EndingType.Harmony, harmonyDelaySeconds));
        }

        private IEnumerator TriggerAfterDelay(EndingType type, float delay)
        {
            manager.PushPause();
            yield return new WaitForSecondsRealtime(delay);
            manager.PopPause();
            Trigger(type);
        }
    }
}
