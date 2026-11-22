using UnityEngine;

namespace GaiasRemedy
{
    public class PlantNode : Interactable
    {
        [SerializeField] private PlantData plant;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [Tooltip("Ground renderer for the hole the plant grows from; it stays visible after the plant is extracted.")]
        [SerializeField] private SpriteRenderer holeRenderer;
        [Tooltip("Solid collider enabled only while the plant is growing here.")]
        [SerializeField] private Collider2D solidCollider;
        [SerializeField] private Sprite gaiaPortrait;

        private static readonly string[] ReturnChoices = { "Return it", "Not now" };

        private bool Collected => Manager != null && Manager.HasFlag(Flags.Collected(plant.id));

        public override bool CanInteract => !Collected || Manager.Inventory.Has(plant);

        private void OnEnable() => GameEvents.PlantReturned += OnPlantReturned;

        private void OnDisable() => GameEvents.PlantReturned -= OnPlantReturned;

        private void Start() => Refresh();

        private void OnPlantReturned(PlantData returned)
        {
            if (returned == plant)
                Refresh();
        }

        public override void Interact(PlayerInteractor interactor)
        {
            if (!Collected)
            {
                Manager.Inventory.Add(plant);
                GameEvents.RaisePlantCollected(plant);
                Refresh();
                Think(plant.pickupThought);
                return;
            }

            if (!Manager.Inventory.Has(plant))
                return;

            GameEvents.RaiseDialogueRequested(new DialogueRequest
            {
                Speaker = "Gaia",
                Portrait = gaiaPortrait,
                Lines = new[] { $"This is where the {plant.displayName} grew. Return it to the earth?" },
                Choices = ReturnChoices,
                OnChoice = choice =>
                {
                    if (choice == 0 && Manager.ReturnPlant(plant))
                        Think($"The {plant.displayName} is back where it belongs.");
                }
            });
        }

        private void Refresh()
        {
            if (plant == null)
                return;

            bool collected = Collected;
            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = plant.plantSprite;
                spriteRenderer.enabled = !collected;
            }
            if (holeRenderer != null)
                holeRenderer.sprite = plant.emptySprite;
            if (solidCollider != null)
                solidCollider.enabled = !collected;
        }
    }
}
