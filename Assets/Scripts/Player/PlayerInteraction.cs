using UnityEngine;
using SurvivalGame.Core;

namespace SurvivalGame.Player
{
    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private float interactionRange = 3f;
        [SerializeField] private LayerMask interactableMask;

        private Camera _camera;
        private IInteractable _currentTarget;

        private void Awake()
        {
            _camera = Camera.main;
        }

        // Raycast check for interaction targets - requires Update for responsiveness
        private void Update()
        {
            if (GameManager.Instance.State != GameState.Playing) return;

            CheckInteraction();

            if (_currentTarget != null && Input.GetKeyDown(KeyCode.E))
                _currentTarget.Interact(gameObject);
        }

        private void CheckInteraction()
        {
            Ray ray = _camera.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f));

            if (Physics.Raycast(ray, out RaycastHit hit, interactionRange, interactableMask))
            {
                var interactable = hit.collider.GetComponent<IInteractable>();
                if (interactable != _currentTarget)
                {
                    _currentTarget = interactable;
                    if (_currentTarget != null)
                        GameEvents.FireInteractionPrompt(_currentTarget.InteractionPrompt);
                    else
                        GameEvents.FireInteractionPromptHidden();
                }
            }
            else if (_currentTarget != null)
            {
                _currentTarget = null;
                GameEvents.FireInteractionPromptHidden();
            }
        }
    }

    public interface IInteractable
    {
        string InteractionPrompt { get; }
        void Interact(GameObject interactor);
    }
}
