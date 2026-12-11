using System;
using System.IO;
using UnityEngine;

namespace GaiasRemedy
{
    public static class SaveSystem
    {
        private const string FileName = "savegame.json";

        private static string MainPath => Path.Combine(Application.persistentDataPath, FileName);
        private static string TempPath => MainPath + ".tmp";
        private static string BackupPath => MainPath + ".bak";

        public static bool Write(SaveData data)
        {
            try
            {
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(TempPath, json);

                if (File.Exists(MainPath))
                {
                    File.Copy(MainPath, BackupPath, true);
                    File.Delete(MainPath);
                }
                File.Move(TempPath, MainPath);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"Could not write save file: {e.Message}");
                return false;
            }
        }

        public static bool TryRead(out SaveData data)
        {
            return TryReadFile(MainPath, out data) || TryReadFile(BackupPath, out data);
        }

        public static void Delete()
        {
            TryDelete(MainPath);
            TryDelete(BackupPath);
            TryDelete(TempPath);
        }

        private static bool TryReadFile(string path, out SaveData data)
        {
            data = null;
            if (!File.Exists(path))
                return false;

            try
            {
                data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
                string error = "empty file";
                if (data != null && data.IsValid(out error))
                    return true;

                Debug.LogWarning($"Ignoring save file '{path}': {error}");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Ignoring unreadable save file '{path}': {e.Message}");
            }

            data = null;
            return false;
        }

        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Could not delete '{path}': {e.Message}");
            }
        }
    }
}
