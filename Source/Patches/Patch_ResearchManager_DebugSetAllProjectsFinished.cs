using HarmonyLib;
using RimWorld;
using Verse;

namespace ResearchTotal
{
    [HarmonyPatch(typeof(ResearchManager), nameof(ResearchManager.DebugSetAllProjectsFinished))]
    public static class Patch_ResearchManager_DebugSetAllProjectsFinished
    {
        public static void Prefix()
        {
            ResearchTotalEngine.NotifyAllProjectsFinished();
        }
    }
}
