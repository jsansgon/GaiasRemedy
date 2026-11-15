using System;
using System.Collections.Generic;
using UnityEngine;

namespace GaiasRemedy
{
    [Serializable]
    public class FusionRecipe
    {
        public PlantData partner;
        public ItemData result;
    }

    [CreateAssetMenu(menuName = "Gaia's Remedy/Plant", fileName = "Plant")]
    public class PlantData : ItemData
    {
        public Color color = Color.white;
        public Sprite plantSprite;
        public Sprite emptySprite;

        [Range(0f, 1f)]
        public float degradationOnExtract = 0.5f;

        public List<FusionRecipe> fusionRecipes = new List<FusionRecipe>();

        public ItemData FuseWith(PlantData other)
        {
            foreach (FusionRecipe recipe in fusionRecipes)
            {
                if (recipe.partner == other)
                    return recipe.result;
            }
            return null;
        }
    }
}
