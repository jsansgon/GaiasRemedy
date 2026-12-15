using System;
using System.Collections.Generic;
using UnityEngine;

namespace GaiasRemedy
{
    [Serializable]
    public class FusionRecipe
    {
        public PlantData partner;
        public List<ItemData> result;
    }

    [CreateAssetMenu(menuName = "Gaia's Remedy/Plant", fileName = "Plant")]
    public class PlantData : ItemData
    {
        public Color color = Color.white;
        public Sprite plantSprite;
        public Sprite emptySprite;

        public List<FusionRecipe> fusionRecipes = new List<FusionRecipe>();

        public List<ItemData> FuseWith(PlantData other)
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
