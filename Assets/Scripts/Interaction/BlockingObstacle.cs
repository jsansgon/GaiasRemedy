using UnityEngine;

namespace GaiasRemedy
{
    public class BlockingObstacle : Interactable
    {
        [SerializeField] private string unlockFlag;
        [SerializeField] private ItemData requiredItem;
        [SerializeField] private bool consumeItem = true;
        [SerializeField] private SpriteRenderer[] renderers;
        [SerializeField] private Sprite openSprite;
        [SerializeField] private Collider2D[] blockingColliders;
        [SerializeField, TextArea] private string lockedThought;
        [SerializeField, TextArea] private string unlockThought;

        private bool IsOpen => Manager != null && Manager.HasFlag(unlockFlag);

        public override bool CanInteract => !IsOpen;

        private void OnEnable() => GameEvents.FlagSet += OnFlagSet;

        private void OnDisable() => GameEvents.FlagSet -= OnFlagSet;

        private void Start() => Refresh();

        private void OnFlagSet(string flag)
        {
            if (flag == unlockFlag)
                Refresh();
        }

        public override void Interact(PlayerInteractor interactor)
        {
            if (IsOpen)
                return;

            if (requiredItem != null && Manager.Inventory.Has(requiredItem))
            {
                if (consumeItem)
                    Manager.Inventory.Remove(requiredItem);
                Manager.SetFlag(unlockFlag);
                Think(unlockThought);
                return;
            }

            Think(lockedThought);
        }

        private void Refresh()
        {
            bool open = IsOpen;
            foreach (Collider2D col in blockingColliders)
            {
                if (col != null)
                    col.enabled = !open;
            }

            if (!open)
                return;

            foreach (SpriteRenderer r in renderers)
            {
                if (r == null)
                    continue;
                if (openSprite != null)
                    r.sprite = openSprite;
                else
                    r.enabled = false;
            }
        }
    }
}
