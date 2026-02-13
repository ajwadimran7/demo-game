using UnityEngine;

namespace SurvivalGame.Core
{
    [System.Serializable]
    public struct CraftingIngredient
    {
        public ItemData item;
        public int quantity;
    }

    [CreateAssetMenu(fileName = "NewRecipe", menuName = "Survival/Recipe")]
    public class CraftingRecipe : ScriptableObject
    {
        public string recipeName;
        public CraftingIngredient[] ingredients;
        public ItemData result;
        public int resultQuantity = 1;
        public float craftTime = 2f;
    }
}
