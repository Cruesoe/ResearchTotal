using HarmonyLib;
using RimWorld;
using Verse;

namespace ResearchTotal
{
    [HarmonyPatch(typeof(ResearchManager), nameof(ResearchManager.ReapplyAllMods))]
    public static class Patch_ResearchManager_ReapplyAllMods
    {
        public static void Prefix()
        {
            ResearchTotalEngine.SnapFinishedProgress();
        }
    }
}
