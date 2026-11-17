using Unity.Cinemachine;
using UnityEngine;

namespace GaiasRemedy
{
    [DefaultExecutionOrder(-50)]
    public class PlayerSpawner : MonoBehaviour
    {
        private void Awake()
        {
            GameManager manager = GameManager.Instance;
            string spawnId = manager != null ? manager.State.spawnId : GameState.StartSpawnId;
            SceneSpawnPoint point = SceneSpawnPoint.Find(spawnId);
            if (point == null)
                return;

            transform.position = point.transform.position;
            if (TryGetComponent(out Rigidbody2D body))
                body.position = point.transform.position;
            if (TryGetComponent(out PlayerMovement movement))
                movement.Face(point.Facing);
        }

        private void Start()
        {
            foreach (CinemachineCamera cam in FindObjectsByType<CinemachineCamera>(FindObjectsSortMode.None))
                cam.PreviousStateIsValid = false;
        }
    }
}
