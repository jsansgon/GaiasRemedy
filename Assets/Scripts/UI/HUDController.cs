using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GaiasRemedy
{
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text dayText;
        [SerializeField] private TMP_Text clockText;
        [SerializeField] private Image dayNightIcon;
        [SerializeField] private Sprite sunIcon;
        [SerializeField] private Sprite moonIcon;
        [SerializeField] private Image[] keyItemIcons;
        [SerializeField] private Image[] plantIcons;
        [SerializeField] private int dayStartsAtHour = 6;
        [SerializeField] private int nightStartsAtHour = 20;

        private void OnEnable()
        {
            GameEvents.SceneReady += OnSceneReady;
            GameEvents.ClockChanged += OnClockChanged;
            GameEvents.InventoryChanged += OnInventoryChanged;
            GameEvents.EndingTriggered += OnEndingTriggered;
        }

        private void OnDisable()
        {
            GameEvents.SceneReady -= OnSceneReady;
            GameEvents.ClockChanged -= OnClockChanged;
            GameEvents.InventoryChanged -= OnInventoryChanged;
            GameEvents.EndingTriggered -= OnEndingTriggered;
        }

        private void OnSceneReady(bool isGameplay) => root.SetActive(isGameplay);

        private void OnEndingTriggered(EndingType _) => root.SetActive(false);

        private void OnClockChanged(int day, int minuteOfDay)
        {
            int totalDays = GameManager.Instance != null ? GameManager.Instance.DayCycle.TotalDays : 7;
            int hour = minuteOfDay / 60;
            dayText.text = $"DAY {day}/{totalDays}";
            clockText.text = $"{hour:00}:{minuteOfDay % 60:00}";

            bool isDay = hour >= dayStartsAtHour && hour < nightStartsAtHour;
            dayNightIcon.sprite = isDay ? sunIcon : moonIcon;
        }

        private void OnInventoryChanged()
        {
            GameManager manager = GameManager.Instance;
            if (manager == null)
                return;

            Fill(keyItemIcons, manager.Inventory.KeyItems());
            Fill(plantIcons, manager.Inventory.PlantsInBag());
        }

        private static void Fill<T>(Image[] icons, List<T> items) where T : ItemData
        {
            if (icons == null)
                return;

            for (int i = 0; i < icons.Length; i++)
            {
                if (icons[i] == null)
                    continue;

                ItemData item = i < items.Count ? items[i] : null;
                icons[i].sprite = item != null ? item.icon : null;
                icons[i].enabled = item != null && item.icon != null;
            }
        }
    }
}
