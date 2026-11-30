using UnityEngine;

namespace ResearchTotal
{
    public class EraSlice
    {
        public string label;
        public int count;
        public float vanilla;
        public float scaled;
        public string countText;
        public string vanillaText;
        public string scaledText;

        public EraSlice(string label)
        {
            this.label = label;
        }

        public void Format()
        {
            countText = count.ToString();
            vanillaText = Points(vanilla);
            scaledText = Points(scaled);
        }

        public static string Points(float value)
        {
            return Mathf.RoundToInt(value).ToString("N0");
        }
    }
}
