using UnityEngine;

namespace GaiasRemedy
{
    public class SceneSpawnPoint : MonoBehaviour
    {
        [SerializeField] private string spawnId;
        [SerializeField] private Vector2 facing = Vector2.down;

        public string SpawnId => spawnId;
        public Vector2 Facing => facing;

        public static SceneSpawnPoint Find(string id)
        {
            SceneSpawnPoint[] points = FindObjectsByType<SceneSpawnPoint>(FindObjectsSortMode.None);
            foreach (SceneSpawnPoint point in points)
            {
                if (point.spawnId == id)
                    return point;
            }
            return points.Length > 0 ? points[0] : null;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, 0.3f);
            Gizmos.DrawLine(transform.position, transform.position + (Vector3)facing * 0.6f);
        }
    }
}
