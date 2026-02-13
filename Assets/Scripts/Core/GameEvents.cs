using System;
using UnityEngine;

namespace SurvivalGame.Core
{
    /// <summary>
    /// Central static event bus. All game communication flows through here.
    /// No MonoBehaviour needed - pure C# events for zero-overhead decoupling.
    /// </summary>
    public static class GameEvents
    {
        // --- Game State ---
        public static event Action OnGameStart;
        public static event Action OnGamePaused;
        public static event Action OnGameResumed;
        public static event Action<string> OnGameOver; // reason

        // --- Player ---
        public static event Action<float, float> OnPlayerHealthChanged; // current, max
        public static event Action OnPlayerDied;
        public static event Action<Vector3> OnPlayerMoved; // position

        // --- Survival Stats ---
        public static event Action<float> OnHungerChanged; // normalized 0-1
        public static event Action<float> OnThirstChanged;
        public static event Action<float> OnStaminaChanged;

        // --- Combat ---
        public static event Action<float> OnEnemyDamaged; // damage dealt
        public static event Action<GameObject> OnEnemyKilled; // enemy object
        public static event Action<int> OnWaveStarted; // wave number
        public static event Action<int> OnWaveCompleted;
        public static event Action<int, int> OnEnemyCountChanged; // alive, total

        // --- Inventory & Crafting ---
        public static event Action<ItemData, int> OnItemPickedUp; // item, quantity
        public static event Action<ItemData, int> OnItemUsed;
        public static event Action<ItemData, int> OnItemDropped;
        public static event Action<ItemData> OnItemCrafted;
        public static event Action OnInventoryChanged;

        // --- Resources ---
        public static event Action<ResourceNode> OnResourceDepleted;
        public static event Action<ResourceType, int> OnResourceGathered; // type, amount

        // --- Environment ---
        public static event Action<bool> OnDayNightChanged; // isDay
        public static event Action<float> OnTimeOfDayChanged; // normalized 0-1

        // --- Weapons ---
        public static event Action<WeaponData> OnWeaponEquipped;
        public static event Action OnWeaponFired;

        // --- UI ---
        public static event Action<string, float> OnNotification; // message, duration
        public static event Action<string> OnInteractionPrompt; // prompt text
        public static event Action OnInteractionPromptHidden;

        // --- Fire methods ---

        public static void FireGameStart() => OnGameStart?.Invoke();
        public static void FireGamePaused() => OnGamePaused?.Invoke();
        public static void FireGameResumed() => OnGameResumed?.Invoke();
        public static void FireGameOver(string reason) => OnGameOver?.Invoke(reason);

        public static void FirePlayerHealthChanged(float current, float max) =>
            OnPlayerHealthChanged?.Invoke(current, max);
        public static void FirePlayerDied() => OnPlayerDied?.Invoke();
        public static void FirePlayerMoved(Vector3 pos) => OnPlayerMoved?.Invoke(pos);

        public static void FireHungerChanged(float val) => OnHungerChanged?.Invoke(val);
        public static void FireThirstChanged(float val) => OnThirstChanged?.Invoke(val);
        public static void FireStaminaChanged(float val) => OnStaminaChanged?.Invoke(val);

        public static void FireEnemyDamaged(float dmg) => OnEnemyDamaged?.Invoke(dmg);
        public static void FireEnemyKilled(GameObject enemy) => OnEnemyKilled?.Invoke(enemy);
        public static void FireWaveStarted(int wave) => OnWaveStarted?.Invoke(wave);
        public static void FireWaveCompleted(int wave) => OnWaveCompleted?.Invoke(wave);
        public static void FireEnemyCountChanged(int alive, int total) =>
            OnEnemyCountChanged?.Invoke(alive, total);

        public static void FireItemPickedUp(ItemData item, int qty) => OnItemPickedUp?.Invoke(item, qty);
        public static void FireItemUsed(ItemData item, int qty) => OnItemUsed?.Invoke(item, qty);
        public static void FireItemDropped(ItemData item, int qty) => OnItemDropped?.Invoke(item, qty);
        public static void FireItemCrafted(ItemData item) => OnItemCrafted?.Invoke(item);
        public static void FireInventoryChanged() => OnInventoryChanged?.Invoke();

        public static void FireResourceDepleted(ResourceNode node) => OnResourceDepleted?.Invoke(node);
        public static void FireResourceGathered(ResourceType type, int amount) =>
            OnResourceGathered?.Invoke(type, amount);

        public static void FireDayNightChanged(bool isDay) => OnDayNightChanged?.Invoke(isDay);
        public static void FireTimeOfDayChanged(float t) => OnTimeOfDayChanged?.Invoke(t);

        public static void FireWeaponEquipped(WeaponData weapon) => OnWeaponEquipped?.Invoke(weapon);
        public static void FireWeaponFired() => OnWeaponFired?.Invoke();

        public static void FireNotification(string msg, float duration = 3f) =>
            OnNotification?.Invoke(msg, duration);
        public static void FireInteractionPrompt(string text) => OnInteractionPrompt?.Invoke(text);
        public static void FireInteractionPromptHidden() => OnInteractionPromptHidden?.Invoke();

        /// <summary>
        /// Call on scene unload to prevent stale references.
        /// </summary>
        public static void ClearAll()
        {
            OnGameStart = null;
            OnGamePaused = null;
            OnGameResumed = null;
            OnGameOver = null;
            OnPlayerHealthChanged = null;
            OnPlayerDied = null;
            OnPlayerMoved = null;
            OnHungerChanged = null;
            OnThirstChanged = null;
            OnStaminaChanged = null;
            OnEnemyDamaged = null;
            OnEnemyKilled = null;
            OnWaveStarted = null;
            OnWaveCompleted = null;
            OnEnemyCountChanged = null;
            OnItemPickedUp = null;
            OnItemUsed = null;
            OnItemDropped = null;
            OnItemCrafted = null;
            OnInventoryChanged = null;
            OnResourceDepleted = null;
            OnResourceGathered = null;
            OnDayNightChanged = null;
            OnTimeOfDayChanged = null;
            OnWeaponEquipped = null;
            OnWeaponFired = null;
            OnNotification = null;
            OnInteractionPrompt = null;
            OnInteractionPromptHidden = null;
        }
    }
}
