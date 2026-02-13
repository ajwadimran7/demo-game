using UnityEngine;
using UnityEngine.UI;
using SurvivalGame.Core;
using SurvivalGame.Player;

namespace SurvivalGame.UI
{
    public class InventoryUI : MonoBehaviour
    {
        [SerializeField] private Transform slotContainer;
        [SerializeField] private GameObject slotPrefab;

        private PlayerInventory _inventory;

        private void OnEnable()
        {
            GameEvents.OnInventoryChanged += RefreshUI;

            if (_inventory == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    _inventory = player.GetComponent<PlayerInventory>();
            }

            RefreshUI();
        }

        private void OnDisable()
        {
            GameEvents.OnInventoryChanged -= RefreshUI;
        }

        private void RefreshUI()
        {
            if (_inventory == null || slotContainer == null) return;

            // Clear existing slots
            foreach (Transform child in slotContainer)
                Destroy(child.gameObject);

            // Create slot for each item
            for (int i = 0; i < _inventory.Slots.Count; i++)
            {
                var slot = _inventory.Slots[i];
                if (slotPrefab == null) continue;

                GameObject slotObj = Instantiate(slotPrefab, slotContainer);

                var icon = slotObj.GetComponentInChildren<Image>();
                if (icon != null && slot.item.icon != null)
                    icon.sprite = slot.item.icon;

                var qtyText = slotObj.GetComponentInChildren<Text>();
                if (qtyText != null)
                    qtyText.text = slot.quantity > 1 ? slot.quantity.ToString() : "";

                int slotIndex = i;
                var button = slotObj.GetComponent<Button>();
                if (button != null)
                    button.onClick.AddListener(() => _inventory.UseItem(slotIndex));
            }
        }
    }
}
