using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using SurvivalGame.Core;

namespace SurvivalGame.Player
{
    [System.Serializable]
    public class InventorySlot
    {
        public ItemData item;
        public int quantity;

        public InventorySlot(ItemData item, int quantity)
        {
            this.item = item;
            this.quantity = quantity;
        }
    }

    public class PlayerInventory : MonoBehaviour
    {
        [SerializeField] private int maxSlots = 20;

        private List<InventorySlot> _slots = new List<InventorySlot>();

        public IReadOnlyList<InventorySlot> Slots => _slots;
        public int MaxSlots => maxSlots;

        public bool AddItem(ItemData item, int quantity = 1)
        {
            var existing = _slots.FirstOrDefault(s => s.item == item && s.quantity < item.maxStack);
            if (existing != null)
            {
                int canAdd = Mathf.Min(quantity, item.maxStack - existing.quantity);
                existing.quantity += canAdd;
                quantity -= canAdd;
            }

            while (quantity > 0)
            {
                if (_slots.Count >= maxSlots)
                {
                    GameEvents.FireNotification("Inventory full!");
                    return false;
                }

                int toAdd = Mathf.Min(quantity, item.maxStack);
                _slots.Add(new InventorySlot(item, toAdd));
                quantity -= toAdd;
            }

            GameEvents.FireItemPickedUp(item, quantity);
            GameEvents.FireInventoryChanged();
            return true;
        }

        public bool RemoveItem(ItemData item, int quantity = 1)
        {
            int remaining = quantity;

            for (int i = _slots.Count - 1; i >= 0 && remaining > 0; i--)
            {
                if (_slots[i].item != item) continue;

                int toRemove = Mathf.Min(remaining, _slots[i].quantity);
                _slots[i].quantity -= toRemove;
                remaining -= toRemove;

                if (_slots[i].quantity <= 0)
                    _slots.RemoveAt(i);
            }

            if (remaining > 0) return false;

            GameEvents.FireInventoryChanged();
            return true;
        }

        public int GetItemCount(ItemData item)
        {
            return _slots.Where(s => s.item == item).Sum(s => s.quantity);
        }

        public bool HasItem(ItemData item, int quantity = 1)
        {
            return GetItemCount(item) >= quantity;
        }

        public void UseItem(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= _slots.Count) return;

            var slot = _slots[slotIndex];
            if (slot.item.itemType != ItemType.Consumable) return;

            var playerHealth = GetComponent<PlayerHealth>();
            var survivalStats = GetComponent<SurvivalStats>();

            if (playerHealth != null && slot.item.healthRestore > 0)
                playerHealth.Heal(slot.item.healthRestore);

            if (survivalStats != null)
            {
                if (slot.item.hungerRestore > 0) survivalStats.RestoreHunger(slot.item.hungerRestore);
                if (slot.item.thirstRestore > 0) survivalStats.RestoreThirst(slot.item.thirstRestore);
            }

            GameEvents.FireItemUsed(slot.item, 1);
            slot.quantity--;
            if (slot.quantity <= 0)
                _slots.RemoveAt(slotIndex);

            GameEvents.FireInventoryChanged();
        }
    }
}
