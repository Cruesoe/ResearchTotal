using HarmonyLib;
using RimWorld;
using Verse;

namespace ResearchTotal
{
    [HarmonyPatch(typeof(ResearchManager), nameof(ResearchManager.FinishProject))]
    public static class Patch_ResearchManager_FinishProject
    {
        public static void Prefix(ResearchProjectDef proj)
        {
            if (proj == null || !ResearchTotalEngine.IsIncluded(proj))
            {
                return;
            }

            ResearchTotalEngine.NotifyProjectFinished(proj);
        }

        public static void Postfix(ResearchProjectDef proj)
        {
            if (proj == null || !ResearchTotalEngine.IsIncluded(proj))
            {
                return;
            }

            float cost = ResearchTotalEngine.GetScaledCost(proj);
            if (cost <= 0f)
            {
                cost = ResearchTotalEngine.OriginalCost(proj);
            }

            ResearchTotalEngine.SetProgress(proj, cost);
            ResearchTotalEngine.SnapFinishedProgress();
        }
    }
}
