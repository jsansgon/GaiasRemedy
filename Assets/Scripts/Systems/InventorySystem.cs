using System.Collections.Generic;
using UnityEngine;

namespace GaiasRemedy
{
    public class InventorySystem : MonoBehaviour
    {
        private GameManager manager;

        private GameState State => manager.State;

        private void Awake()
        {
            manager = GetComponent<GameManager>();
        }

        private List<string> ListFor(ItemData item) => item is PlantData ? State.bagPlants : State.keyItems;

        public bool Has(ItemData item) => item != null && ListFor(item).Contains(item.id);

        public bool Add(ItemData item)
        {
            if (item == null || Has(item))
                return false;

            ListFor(item).Add(item.id);
            GameEvents.RaiseInventoryChanged();
            return true;
        }

        public bool Remove(ItemData item)
        {
            if (item == null || !ListFor(item).Remove(item.id))
                return false;

            GameEvents.RaiseInventoryChanged();
            return true;
        }

        public IReadOnlyList<string> PlantIds => State.bagPlants;
        public IReadOnlyList<string> KeyItemIds => State.keyItems;

        public List<PlantData> PlantsInBag()
        {
            List<PlantData> plants = new List<PlantData>();
            foreach (string id in State.bagPlants)
            {
                if (manager.FindItem(id) is PlantData plant)
                    plants.Add(plant);
            }
            return plants;
        }

        public List<ItemData> KeyItems()
        {
            List<ItemData> items = new List<ItemData>();
            foreach (string id in State.keyItems)
            {
                ItemData item = manager.FindItem(id);
                if (item != null)
                    items.Add(item);
            }
            return items;
        }
    }
}
