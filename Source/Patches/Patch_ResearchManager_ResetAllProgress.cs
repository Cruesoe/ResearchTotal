using HarmonyLib;
using RimWorld;
using Verse;

namespace ResearchTotal
{
    [HarmonyPatch(typeof(ResearchManager), nameof(ResearchManager.ResetAllProgress))]
    public static class Patch_ResearchManager_ResetAllProgress
    {
        public static void Postfix()
        {
            ResearchTotalEngine.NotifyReset();
        }
    }
}
