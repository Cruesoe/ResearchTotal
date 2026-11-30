using RimWorld;
using Verse;

namespace ResearchTotal
{
    // Settings page text, translated once per language.
    public static class Labels
    {
        private static LoadedLanguage language;

        public static string StandardOpen = "";
        public static string StandardClosed = "";
        public static string StandardTip = "";
        public static string StandardResetTip = "";
        public static string AnomalyOpen = "";
        public static string AnomalyClosed = "";
        public static string AnomalyTip = "";
        public static string AnomalyResetTip = "";
        public static string AnomalyNote = "";
        public static string GravshipOpen = "";
        public static string GravshipClosed = "";
        public static string GravshipTip = "";
        public static string GravshipResetTip = "";
        public static string GravshipNote = "";
        public static string Reset = "";
        public static string RoundTo = "";
        public static string RoundKnowledgeTo = "";
        public static string PointTarget = "";
        public static string KnowledgeTarget = "";
        public static string EraWeights = "";
        public static string CategoryWeights = "";
        public static string Vanilla = "";
        public static string Animal = "";
        public static string Neolithic = "";
        public static string Medieval = "";
        public static string Industrial = "";
        public static string Spacer = "";
        public static string Ultra = "";
        public static string Basic = "";
        public static string Advanced = "";
        public static string Era = "";
        public static string Category = "";
        public static string Techs = "";
        public static string Scaled = "";
        public static string Total = "";
        public static string VanillaTree = "";
        public static string VanillaAnomaly = "";
        public static string VanillaGravtech = "";
        public static string ScaledTotal = "";
        public static string Completed = "";

        // True when the text was rebuilt.
        public static bool EnsureCurrent()
        {
            if (language != null && language == LanguageDatabase.activeLanguage)
            {
                return false;
            }

            language = LanguageDatabase.activeLanguage;
            string standard = "ResearchTotal_Standard".Translate();
            StandardOpen = Open(standard);
            StandardClosed = Closed(standard);
            StandardTip = "ResearchTotal_StandardTip".Translate();
            StandardResetTip = "ResearchTotal_ResetTip".Translate(standard);
            string anomaly = "ResearchTotal_Anomaly".Translate();
            AnomalyOpen = Open(anomaly);
            AnomalyClosed = Closed(anomaly);
            AnomalyTip = "ResearchTotal_AnomalyTip".Translate();
            AnomalyResetTip = "ResearchTotal_ResetTip".Translate(anomaly);
            AnomalyNote = "ResearchTotal_AnomalyNote".Translate();
            string gravship = "ResearchTotal_Gravship".Translate();
            GravshipOpen = Open(gravship);
            GravshipClosed = Closed(gravship);
            GravshipTip = "ResearchTotal_GravshipTip".Translate();
            GravshipResetTip = "ResearchTotal_ResetTip".Translate(gravship);
            GravshipNote = "ResearchTotal_GravshipNote".Translate();
            Reset = "Reset".Translate();
            RoundTo = "ResearchTotal_RoundTo".Translate();
            RoundKnowledgeTo = "ResearchTotal_RoundKnowledgeTo".Translate();
            PointTarget = "ResearchTotal_PointTarget".Translate();
            KnowledgeTarget = "ResearchTotal_KnowledgeTarget".Translate();
            EraWeights = "ResearchTotal_EraWeights".Translate();
            CategoryWeights = "ResearchTotal_CategoryWeights".Translate();
            Vanilla = "ResearchTotal_Vanilla".Translate();
            Animal = "ResearchTotal_AnimalShort".Translate();
            Neolithic = "ResearchTotal_NeolithicShort".Translate();
            Medieval = "ResearchTotal_MedievalShort".Translate();
            Industrial = "ResearchTotal_IndustrialShort".Translate();
            Spacer = "ResearchTotal_SpacerShort".Translate();
            Ultra = "ResearchTotal_UltraShort".Translate();
            Basic = ModsConfig.AnomalyActive ? KnowledgeCategoryDefOf.Basic.LabelCap.ToString() : "";
            Advanced = ModsConfig.AnomalyActive ? KnowledgeCategoryDefOf.Advanced.LabelCap.ToString() : "";
            Era = "ResearchTotal_Era".Translate();
            Category = "ResearchTotal_Category".Translate();
            Techs = "ResearchTotal_Techs".Translate();
            Scaled = "ResearchTotal_Scaled".Translate();
            Total = "ResearchTotal_Total".Translate();
            VanillaTree = "ResearchTotal_VanillaTree".Translate();
            VanillaAnomaly = "ResearchTotal_VanillaAnomaly".Translate();
            VanillaGravtech = "ResearchTotal_VanillaGravtech".Translate();
            ScaledTotal = "ResearchTotal_ScaledTotal".Translate();
            Completed = "ResearchTotal_Completed".Translate();
            return true;
        }

        private static string Open(string label)
        {
            return "▼  " + label;
        }

        private static string Closed(string label)
        {
            return "▶  " + label;
        }
    }
}
