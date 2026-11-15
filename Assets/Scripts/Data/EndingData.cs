using System;
using System.Collections.Generic;
using UnityEngine;

namespace GaiasRemedy
{
    [Serializable]
    public class EndingSlide
    {
        public Sprite image;

        [TextArea(2, 4)]
        public string text;
    }

    [CreateAssetMenu(menuName = "Gaia's Remedy/Ending", fileName = "Ending")]
    public class EndingData : ScriptableObject
    {
        public EndingType type;
        public string title;
        public Color backgroundColor = Color.black;
        public List<EndingSlide> slides = new List<EndingSlide>();
        public string primaryButtonLabel = "Play again";
    }
}
