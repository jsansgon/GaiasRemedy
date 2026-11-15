using UnityEngine;

namespace GaiasRemedy
{
    [CreateAssetMenu(menuName = "Gaia's Remedy/Item", fileName = "Item")]
    public class ItemData : ScriptableObject
    {
        public string id;
        public string displayName;
        public Sprite icon;

        [TextArea(2, 4)]
        public string pickupThought;
    }
}
