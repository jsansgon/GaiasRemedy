using System;
using UnityEngine;

namespace GaiasRemedy
{
    [Serializable]
    public class SaveData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public string savedAtUtc;
        public string sceneName;
        public Vector2 playerPosition;
        public Vector2 playerFacing = Vector2.down;
        public GameState state;

        public bool IsValid(out string error)
        {
            error = null;

            if (version != CurrentVersion)
                error = $"Unsupported save version {version}.";
            else if (state == null)
                error = "Save has no game state.";
            else if (!SceneNames.IsGameplay(sceneName))
                error = $"Unknown scene '{sceneName}'.";
            else if (float.IsNaN(playerPosition.x) || float.IsNaN(playerPosition.y))
                error = "Invalid player position.";

            return error == null;
        }
    }
}
