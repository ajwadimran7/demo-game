using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using SurvivalGame.Core;
using SurvivalGame.Player;

namespace SurvivalGame.Survival
{
    public class CraftingSystem : Singleton<CraftingSystem>
    {
        [SerializeField] private CraftingRecipe[] availableRecipes;

        private PlayerInventory _playerInventory;
        private bool _isCrafting;

        public IReadOnlyList<CraftingRecipe> Recipes => availableRecipes;
        public bool IsCrafting => _isCrafting;

        private void Start()
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                _playerInventory = player.GetComponent<PlayerInventory>();
        }

        public bool CanCraft(CraftingRecipe recipe)
        {
            if (_playerInventory == null || recipe == null) return false;

            foreach (var ingredient in recipe.ingredients)
            {
                if (!_playerInventory.HasItem(ingredient.item, ingredient.quantity))
                    return false;
            }
            return true;
        }

        public void Craft(CraftingRecipe recipe)
        {
            if (!CanCraft(recipe) || _isCrafting) return;
            StartCoroutine(CraftRoutine(recipe));
        }

        private IEnumerator CraftRoutine(CraftingRecipe recipe)
        {
            _isCrafting = true;
            GameEvents.FireNotification("Crafting " + recipe.recipeName + "...");

            yield return new WaitForSeconds(recipe.craftTime);

            // Verify ingredients still available after craft time
            if (!CanCraft(recipe))
            {
                _isCrafting = false;
                GameEvents.FireNotification("Missing ingredients!");
                yield break;
            }

            // Consume ingredients
            foreach (var ingredient in recipe.ingredients)
                _playerInventory.RemoveItem(ingredient.item, ingredient.quantity);

            // Add result
            _playerInventory.AddItem(recipe.result, recipe.resultQuantity);
            GameEvents.FireItemCrafted(recipe.result);
            GameEvents.FireNotification("Crafted " + recipe.recipeName + "!");

            _isCrafting = false;
        }
    }
}
