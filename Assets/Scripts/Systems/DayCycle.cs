using UnityEngine;

namespace GaiasRemedy
{
    public class DayCycle : MonoBehaviour
    {
        [SerializeField] private float secondsPerDay = 60f;
        [SerializeField] private int totalDays = 7;
        [SerializeField] private int gameMinutesPerStep = 5;
        [SerializeField] private int dayStartHour = 6;

        private const int MinutesPerDay = 24 * 60;

        private GameManager manager;
        private int lastPublishedStep = -1;

        public int TotalDays => totalDays;

        private void Awake()
        {
            manager = GetComponent<GameManager>();
        }

        private void Update()
        {
            if (!manager.InGameplay || manager.IsTimePaused)
                return;

            GameState state = manager.State;
            state.secondsIntoDay += Time.deltaTime;

            while (state.secondsIntoDay >= secondsPerDay)
            {
                if (state.day >= totalDays)
                {
                    state.secondsIntoDay = secondsPerDay;
                    manager.Endings.Trigger(EndingType.TimeUp);
                    return;
                }

                state.secondsIntoDay -= secondsPerDay;
                state.day++;
                GameEvents.RaiseDayChanged(state.day);
            }

            PublishClock(false);
        }

        public int CurrentMinuteOfDay()
        {
            return (dayStartHour * 60 + CurrentStep() * gameMinutesPerStep) % MinutesPerDay;
        }

        public void PublishClock(bool force)
        {
            int step = CurrentStep();
            if (!force && step == lastPublishedStep)
                return;

            lastPublishedStep = step;
            GameEvents.RaiseClockChanged(manager.State.day, CurrentMinuteOfDay());
        }

        private int CurrentStep()
        {
            float progress = Mathf.Clamp01(manager.State.secondsIntoDay / secondsPerDay);
            int elapsedMinutes = Mathf.Min(MinutesPerDay - 1, Mathf.FloorToInt(progress * MinutesPerDay));
            return elapsedMinutes / gameMinutesPerStep;
        }
    }
}
