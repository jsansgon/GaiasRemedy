using UnityEngine;

namespace GaiasRemedy
{
    [RequireComponent(typeof(Collider2D))]
    public class SceneExit : MonoBehaviour
    {
        [SerializeField] private string targetScene;
        [SerializeField] private string targetSpawnId;

        private bool used;

        private void Reset() => GetComponent<Collider2D>().isTrigger = true;

        private void OnTriggerEnter2D(Collider2D other)
        {
            GameManager manager = GameManager.Instance;
            if (used || manager == null || manager.InputLocked || !other.CompareTag("Player"))
                return;

            used = true;
            manager.LoadScene(targetScene, targetSpawnId);
        }
    }
}
