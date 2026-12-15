using System;
using System.Buffers;
using System.Collections.Generic;
using UnityEngine;

namespace GaiasRemedy
{
    public class Greenhouse : Interactable
    {
        private static readonly int[] FillOrder = { 2, 1, 3, 0, 4 };
        private const string VegetableOilId = "vegetable_oil";

        [SerializeField] private int tableIndex;
        [SerializeField] private SpriteRenderer[] bedPlantRenderers = new SpriteRenderer[GameState.BedsPerTable];
        [SerializeField] private Sprite gaiaPortrait;

        private string[] Beds => Manager.State.greenhouseBeds;

        private int BedSlot(int bed) => tableIndex * GameState.BedsPerTable + bed;

        private void OnEnable() => GameEvents.GreenhouseChanged += Refresh;

        private void OnDisable() => GameEvents.GreenhouseChanged -= Refresh;

        private void Start() => Refresh();

        public override void Interact(PlayerInteractor interactor)
        {
            List<PlantData> bag = Manager.Inventory.PlantsInBag();
            if (bag.Count > 0)
            {
                PlacePlants(bag);
                return;
            }

            List<PlantData> onTable = PlantsOnThisTable();
            if (onTable.Count == 0)
            {
                Think("An old botany table. The soil is fresh and soft.");
                return;
            }

            OpenTableDialogue();
        }

        private void PlacePlants(List<PlantData> plants)
        {
            List<string> placed = new List<string>();
            foreach (PlantData plant in plants)
            {
                int slot = FreeSlot();
                if (slot < 0)
                    break;

                Beds[slot] = plant.id;
                Manager.Inventory.Remove(plant);
                placed.Add(plant.displayName);
            }

            if (placed.Count == 0)
            {
                Think("There is no room left on this table.");
                return;
            }

            GameEvents.RaiseGreenhouseChanged();
            Think(placed.Count == 1
                ? $"The {placed[0]} will rest here for now."
                : $"The {string.Join(" and the ", placed)} will rest here for now.");
        }

        private int FreeSlot()
        {
            foreach (int bed in FillOrder)
            {
                int slot = BedSlot(bed);
                if (slot < Beds.Length && string.IsNullOrEmpty(Beds[slot]))
                    return slot;
            }
            return -1;
        }

        private List<PlantData> PlantsOnThisTable()
        {
            List<PlantData> plants = new List<PlantData>();
            for (int bed = 0; bed < GameState.BedsPerTable; bed++)
            {
                int slot = BedSlot(bed);
                if (slot < Beds.Length && Manager.FindItem(Beds[slot]) is PlantData plant)
                    plants.Add(plant);
            }
            return plants;
        }

        private List<ItemData> FindFusionResult()
        {
            if (Manager.HasFlag(Flags.SeedFused))
                return null;

            List<PlantData> all = new List<PlantData>();
            foreach (string id in Beds)
            {
                if (Manager.FindItem(id) is PlantData plant)
                    all.Add(plant);
            }

            for (int i = 0; i < all.Count; i++)
            {
                for (int j = 0; j < all.Count; j++)
                {
                    List<ItemData> result = i != j ? all[i].FuseWith(all[j]) : null;
                    if (result != null)
                        return result;
                }
            }
            return null;
        }

        private void OpenTableDialogue()
        {
            List<ItemData> fusionResult = FindFusionResult();
            List<string> choices = new List<string>();
            List<Action> actions = new List<Action>();

            if (fusionResult != null)
            {
                choices.Add("Seed Fusion");
                actions.Add(() => Fuse(fusionResult));
            }

            choices.Add("Take them back");
            actions.Add(TakePlantsBack);
            choices.Add("Not now");
            actions.Add(null);

            GameEvents.RaiseDialogueRequested(new DialogueRequest
            {
                Speaker = "Gaia",
                Portrait = gaiaPortrait,
                Lines = fusionResult != null
                    ? new[] { "The Sunpetal and the Tidebloom are resting side by side...", "Maybe their seeds could become something new." }
                    : new[] { "The plants are resting in the soil." },
                Choices = choices.ToArray(),
                OnChoice = choice =>
                {
                    if (choice >= 0 && choice < actions.Count)
                        actions[choice]?.Invoke();
                }
            });
        }

        private void TakePlantsBack()
        {
            for (int bed = 0; bed < GameState.BedsPerTable; bed++)
            {
                int slot = BedSlot(bed);
                if (slot >= Beds.Length || !(Manager.FindItem(Beds[slot]) is PlantData plant))
                    continue;

                Beds[slot] = "";
                Manager.Inventory.Add(plant);
            }

            GameEvents.RaiseGreenhouseChanged();
            Think("I'll keep them in my bag.");
        }

        private void Fuse(List<ItemData> results)
        {
            foreach (ItemData result in results)
            {
                Manager.Inventory.Add(result);
                Think(result.pickupThought);
            }

            Manager.SetFlag(Flags.SeedFused);
        }

        private void Refresh()
        {
            if (Manager == null)
                return;

            for (int bed = 0; bed < bedPlantRenderers.Length; bed++)
            {
                SpriteRenderer target = bedPlantRenderers[bed];
                if (target == null)
                    continue;

                int slot = BedSlot(bed);
                PlantData plant = slot < Beds.Length ? Manager.FindItem(Beds[slot]) as PlantData : null;
                target.sprite = plant != null ? plant.plantSprite : null;
            }
        }
    }
}
