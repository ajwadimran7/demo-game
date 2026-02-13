using UnityEngine;

namespace SurvivalGame.Core
{
    public class DestroyAfter : MonoBehaviour
    {
        [SerializeField] private float lifetime = 3f;

        private void Start()
        {
            Destroy(gameObject, lifetime);
        }
    }
}
