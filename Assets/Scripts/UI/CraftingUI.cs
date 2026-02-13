using UnityEngine;
using UnityEngine.UI;
using SurvivalGame.Core;
using SurvivalGame.Survival;

namespace SurvivalGame.UI
{
    public class CraftingUI : MonoBehaviour
    {
        [SerializeField] private Transform recipeContainer;
        [SerializeField] private GameObject recipePrefab;

        private void OnEnable()
        {
            RefreshRecipes();
            GameEvents.OnInventoryChanged += RefreshRecipes;
        }

        private void OnDisable()
        {
            GameEvents.OnInventoryChanged -= RefreshRecipes;
        }

        private void RefreshRecipes()
        {
            if (recipeContainer == null) return;

            foreach (Transform child in recipeContainer)
                Destroy(child.gameObject);

            var crafting = CraftingSystem.Instance;
            if (crafting == null) return;

            foreach (var recipe in crafting.Recipes)
            {
                if (recipePrefab == null) continue;

                GameObject entry = Instantiate(recipePrefab, recipeContainer);

                var nameText = entry.GetComponentInChildren<Text>();
                if (nameText != null)
                    nameText.text = recipe.recipeName;

                var button = entry.GetComponent<Button>();
                bool canCraft = crafting.CanCraft(recipe);

                if (button != null)
                {
                    var capturedRecipe = recipe;
                    button.interactable = canCraft;
                    button.onClick.AddListener(() => crafting.Craft(capturedRecipe));
                }
            }
        }
    }
}
