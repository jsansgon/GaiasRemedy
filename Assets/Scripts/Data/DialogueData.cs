using System;
using System.Collections.Generic;
using UnityEngine;

namespace GaiasRemedy
{
    [Serializable]
    public class DialogueEntry
    {
        public string key;

        [TextArea(2, 4)]
        public string[] lines;
    }

    [CreateAssetMenu(menuName = "Gaia's Remedy/Dialogue", fileName = "Dialogue")]
    public class DialogueData : ScriptableObject
    {
        public string speakerName;
        public Sprite portrait;
        public List<DialogueEntry> entries = new List<DialogueEntry>();

        public string[] GetLines(string key)
        {
            foreach (DialogueEntry entry in entries)
            {
                if (entry.key == key)
                    return entry.lines;
            }
            return null;
        }

        public DialogueRequest CreateRequest(string key, string fallbackKey = "default")
        {
            string[] lines = GetLines(key) ?? GetLines(fallbackKey);
            if (lines == null || lines.Length == 0)
                return null;

            return new DialogueRequest
            {
                Speaker = speakerName,
                Portrait = portrait,
                Lines = lines
            };
        }
    }
}
