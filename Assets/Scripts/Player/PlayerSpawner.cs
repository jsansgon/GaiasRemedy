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

            if (manager != null && manager.TryConsumePlayerPlacement(out Vector2 savedPosition, out Vector2 savedFacing))
            {
                Place(savedPosition, savedFacing);
                return;
            }

            string spawnId = manager != null ? manager.State.spawnId : GameState.StartSpawnId;
            SceneSpawnPoint point = SceneSpawnPoint.Find(spawnId);
            if (point != null)
                Place(point.transform.position, point.Facing);
        }

        private void Place(Vector2 position, Vector2 facing)
        {
            transform.position = position;
            if (TryGetComponent(out Rigidbody2D body))
                body.position = position;
            if (TryGetComponent(out PlayerMovement movement))
                movement.Face(facing);
        }

        private void Start()
        {
            foreach (CinemachineCamera cam in FindObjectsByType<CinemachineCamera>())
                cam.PreviousStateIsValid = false;
        }
    }
}
