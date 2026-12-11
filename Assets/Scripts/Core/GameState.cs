using System;
using System.Collections.Generic;
using UnityEngine;

namespace GaiasRemedy
{
    public enum QuestState
    {
        NotStarted,
        Requested,
        Completed
    }

    public enum NPCState
    {
        Healthy,
        Sick,
        Absent,
        Recovered
    }

    public static class Flags
    {
        public const string ReedsCut = "reeds_cut";
        public const string SeedFused = "seed_fused";
        public const string FenceOpened = "fence_opened";
        public const string HeartleafPlanted = "heartleaf_planted";

        public const string CollectedPrefix = "collected_";

        public static string Collected(string plantId) => CollectedPrefix + plantId;
    }

    public static class SceneNames
    {
        public const string MainMenu = "Scene_MainMenu";
        public const string GaiasHouse = "Scene_GaiasHouse";
        public const string Village = "Scene_Village";
        public const string Forest = "Scene_Forest";
        public const string LakePath = "Scene_LakePath";
        public const string FieldPath = "Scene_FieldPath";
        public const string Greenhouse = "Scene_Greenhouse";

        private static readonly HashSet<string> GameplayScenes = new()
        {
            GaiasHouse,
            Village,
            Forest,
            LakePath,
            FieldPath,
            Greenhouse
        };

        public static bool IsGameplay(string sceneName) => GameplayScenes.Contains(sceneName);
    }

    [Serializable]
    public class GameState
    {
        public const string StartSpawnId = "HouseStart";

        public int day = 1;
        public float secondsIntoDay;
        public float degradation;
        public const int BedsPerTable = 5;
        public const int TableCount = 1;

        public List<string> bagPlants = new List<string>();
        public List<string> keyItems = new List<string>();
        public string[] greenhouseBeds = { "", "", "", "", "" };
        public QuestState rosemaryQuest = QuestState.NotStarted;
        public List<string> flags = new List<string>();
        public string spawnId = StartSpawnId;

        public bool HasFlag(string flag) => flags.Contains(flag);

        public bool AddFlag(string flag)
        {
            if (string.IsNullOrEmpty(flag) || flags.Contains(flag))
                return false;

            flags.Add(flag);
            return true;
        }

        public bool RemoveFlag(string flag) => flags.Remove(flag);

        public bool AnyPlantCollected()
        {
            foreach (string flag in flags)
            {
                if (flag.StartsWith(Flags.CollectedPrefix))
                    return true;
            }
            return false;
        }

        public int MissingSacredPlants()
        {
            int missing = HasFlag(Flags.HeartleafPlanted) ? 0 : 1;

            foreach (string flag in flags)
            {
                if (flag.StartsWith(Flags.CollectedPrefix))
                    missing++;
            }

            return missing;
        }

        public float ComputeDegradation() => Mathf.Clamp01((MissingSacredPlants() - 1) / 2f);

        public bool IsFullyRestored => MissingSacredPlants() == 0;

        public bool IsOnAnyTable(string plantId) => System.Array.IndexOf(greenhouseBeds, plantId) >= 0;

        public string ToJson() => JsonUtility.ToJson(this, true);

        public static GameState FromJson(string json) => JsonUtility.FromJson<GameState>(json);

        public void Sanitize(int totalDays)
        {
            bagPlants ??= new List<string>();
            keyItems ??= new List<string>();
            flags ??= new List<string>();

            int beds = BedsPerTable * TableCount;
            if (greenhouseBeds == null || greenhouseBeds.Length != beds)
            {
                string[] resized = new string[beds];
                for (int i = 0; i < beds; i++)
                    resized[i] = greenhouseBeds != null && i < greenhouseBeds.Length ? greenhouseBeds[i] ?? "" : "";
                greenhouseBeds = resized;
            }

            day = Mathf.Clamp(day, 1, totalDays);
            secondsIntoDay = Mathf.Max(0f, secondsIntoDay);
            degradation = ComputeDegradation();
        }
    }
}
