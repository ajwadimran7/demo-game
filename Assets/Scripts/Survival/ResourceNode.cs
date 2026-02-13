using UnityEngine;
using SurvivalGame.Core;
using SurvivalGame.Player;

namespace SurvivalGame.Core
{
    public class ResourceNode : MonoBehaviour, IInteractable
    {
        [SerializeField] private ResourceType resourceType;
        [SerializeField] private ItemData resourceItem;
        [SerializeField] private int maxResources = 5;
        [SerializeField] private float gatherDamageThreshold = 10f;
        [SerializeField] private GameObject depletedEffect;

        private int _remainingResources;
        private float _accumulatedDamage;

        public string InteractionPrompt => "Press E to gather " + resourceType;

        private void Awake()
        {
            _remainingResources = maxResources;
        }

        public void Interact(GameObject interactor)
        {
            Gather(gatherDamageThreshold);
            GiveResource(interactor);
        }

        public void Gather(float damage)
        {
            _accumulatedDamage += damage;

            if (_accumulatedDamage >= gatherDamageThreshold)
            {
                _accumulatedDamage = 0f;
                GiveResource(GameObject.FindGameObjectWithTag("Player"));
            }
        }

        private void GiveResource(GameObject receiver)
        {
            if (_remainingResources <= 0 || resourceItem == null) return;

            var inventory = receiver?.GetComponent<PlayerInventory>();
            if (inventory != null && inventory.AddItem(resourceItem))
            {
                _remainingResources--;
                GameEvents.FireResourceGathered(resourceType, 1);
                GameEvents.FireNotification("+" + 1 + " " + resourceItem.itemName);

                if (_remainingResources <= 0)
                    Deplete();
            }
        }

        private void Deplete()
        {
            GameEvents.FireResourceDepleted(this);

            if (depletedEffect != null)
                Instantiate(depletedEffect, transform.position, Quaternion.identity);

            Destroy(gameObject);
        }
    }
}
