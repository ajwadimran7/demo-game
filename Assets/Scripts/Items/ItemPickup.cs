using UnityEngine;
using SurvivalGame.Core;
using SurvivalGame.Player;

namespace SurvivalGame.Items
{
    public class ItemPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private ItemData item;
        [SerializeField] private int quantity = 1;
        [SerializeField] private float bobSpeed = 2f;
        [SerializeField] private float bobHeight = 0.3f;
        [SerializeField] private float rotateSpeed = 90f;

        private Vector3 _startPos;

        public string InteractionPrompt => "Press E to pick up " + item.itemName;

        private void Start()
        {
            _startPos = transform.position;
            StartCoroutine(AnimateRoutine());
        }

        public void Interact(GameObject interactor)
        {
            var inventory = interactor.GetComponent<PlayerInventory>();
            if (inventory != null && inventory.AddItem(item, quantity))
            {
                GameEvents.FireNotification("Picked up " + quantity + "x " + item.itemName);
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Bob and rotate animation via coroutine instead of Update.
        /// </summary>
        private System.Collections.IEnumerator AnimateRoutine()
        {
            float t = 0f;
            while (true)
            {
                t += 0.05f;
                float yOffset = Mathf.Sin(t * bobSpeed) * bobHeight;
                transform.position = _startPos + Vector3.up * yOffset;
                transform.Rotate(Vector3.up, rotateSpeed * 0.05f);
                yield return new WaitForSeconds(0.05f);
            }
        }
    }
}
