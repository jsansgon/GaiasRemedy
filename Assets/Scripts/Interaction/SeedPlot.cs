using UnityEngine;

namespace GaiasRemedy
{
    public class SeedPlot : Interactable
    {
        [SerializeField] private ItemData seed;
        [Tooltip("Ground renderer for the hole; always visible, the Heartleaf grows on top of it.")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private SpriteRenderer plantRenderer;
        [SerializeField] private Sprite emptySprite;
        [SerializeField] private Sprite grownSprite;

        private bool Planted => Manager != null && Manager.HasFlag(Flags.HeartleafPlanted);

        public override bool CanInteract => !Planted;

        private void Start() => Refresh();

        public override void Interact(PlayerInteractor interactor)
        {
            if (Planted)
                return;

            if (!Manager.Inventory.Has(seed))
            {
                Think("An empty hole in the earth. Something could grow here.");
                return;
            }

            Manager.Inventory.Remove(seed);
            Manager.SetFlag(Flags.HeartleafPlanted);
            Refresh();

            string missing = MissingPlants();
            Think(string.IsNullOrEmpty(missing)
                ? "The Heartleaf! The colours are coming back..."
                : $"The Heartleaf! ...but the land still misses the {missing}.");
        }

        private string MissingPlants()
        {
            System.Collections.Generic.List<string> names = new System.Collections.Generic.List<string>();
            foreach (string flag in Manager.State.flags)
            {
                if (!flag.StartsWith(Flags.CollectedPrefix))
                    continue;

                ItemData plant = Manager.FindItem(flag.Substring(Flags.CollectedPrefix.Length));
                if (plant != null)
                    names.Add(plant.displayName);
            }
            return string.Join(" and the ", names);
        }

        private void Refresh()
        {
            if (spriteRenderer != null)
                spriteRenderer.sprite = emptySprite;
            if (plantRenderer != null)
            {
                plantRenderer.sprite = grownSprite;
                plantRenderer.enabled = Planted;
            }
        }
    }
}
