using System;
using UnityEngine;

namespace GaiasRemedy
{
    public enum EndingType
    {
        Selfish,
        Harmony,
        TimeUp
    }

    public static class GameEvents
    {
        public static event Action NewGameStarted;
        public static event Action<bool> SceneReady;
        public static event Action<PlantData> PlantCollected;
        public static event Action<PlantData> PlantReturned;
        public static event Action<float> DegradationChanged;
        public static event Action<int> DayChanged;
        public static event Action<int, int> ClockChanged;
        public static event Action InventoryChanged;
        public static event Action<QuestState> QuestStateChanged;
        public static event Action GreenhouseChanged;
        public static event Action<string> FlagSet;
        public static event Action<string> ThoughtRequested;
        public static event Action<DialogueRequest> DialogueRequested;
        public static event Action<EndingType> EndingTriggered;

        public static void RaiseNewGameStarted() => NewGameStarted?.Invoke();
        public static void RaiseSceneReady(bool isGameplay) => SceneReady?.Invoke(isGameplay);
        public static void RaisePlantCollected(PlantData plant) => PlantCollected?.Invoke(plant);
        public static void RaisePlantReturned(PlantData plant) => PlantReturned?.Invoke(plant);
        public static void RaiseDegradationChanged(float degradation) => DegradationChanged?.Invoke(degradation);
        public static void RaiseDayChanged(int day) => DayChanged?.Invoke(day);
        public static void RaiseClockChanged(int day, int minuteOfDay) => ClockChanged?.Invoke(day, minuteOfDay);
        public static void RaiseInventoryChanged() => InventoryChanged?.Invoke();
        public static void RaiseQuestStateChanged(QuestState state) => QuestStateChanged?.Invoke(state);
        public static void RaiseGreenhouseChanged() => GreenhouseChanged?.Invoke();
        public static void RaiseFlagSet(string flag) => FlagSet?.Invoke(flag);
        public static void RaiseThought(string text) => ThoughtRequested?.Invoke(text);
        public static void RaiseDialogueRequested(DialogueRequest request) => DialogueRequested?.Invoke(request);
        public static void RaiseEndingTriggered(EndingType ending) => EndingTriggered?.Invoke(ending);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSubscribers()
        {
            NewGameStarted = null;
            SceneReady = null;
            PlantCollected = null;
            PlantReturned = null;
            DegradationChanged = null;
            DayChanged = null;
            ClockChanged = null;
            InventoryChanged = null;
            QuestStateChanged = null;
            GreenhouseChanged = null;
            FlagSet = null;
            ThoughtRequested = null;
            DialogueRequested = null;
            EndingTriggered = null;
        }
    }

    public class DialogueRequest
    {
        public string Speaker;
        public Sprite Portrait;
        public string[] Lines;
        public string[] Choices;
        public Action<int> OnChoice;
        public Action OnComplete;
    }
}
