using UnityEngine;
using SurvivalGame.Core;

namespace SurvivalGame.Core
{
    /// <summary>
    /// Attach to a GameObject in each gameplay scene.
    /// Fires GameStart event after all Awake/Start calls complete.
    /// </summary>
    public class LevelInitializer : MonoBehaviour
    {
        [SerializeField] private float startDelay = 0.5f;

        private System.Collections.IEnumerator Start()
        {
            yield return new WaitForSeconds(startDelay);
            GameManager.Instance.StartGame();
        }
    }
}
