using HarmonyLib;
using RimWorld;
using Verse;

namespace ResearchTotal
{
    // Vanilla works out the bonus and its letter from baseCost, so it holds the scaled cost for the call.
    [HarmonyPatch(typeof(ResearchManager), nameof(ResearchManager.ApplyTechprint))]
    public static class Patch_ResearchManager_ApplyTechprint
    {
        public static void Prefix(ResearchProjectDef proj, out float __state)
        {
            __state = float.NaN;
            if (proj == null || proj.baseCost <= 0f)
            {
                return;
            }

            float cost = ResearchTotalEngine.GetScaledCost(proj);
            if (cost <= 0f)
            {
                return;
            }

            __state = proj.baseCost;
            proj.baseCost = cost;
        }

        public static void Finalizer(ResearchProjectDef proj, float __state)
        {
            if (!float.IsNaN(__state) && proj != null)
            {
                proj.baseCost = __state;
            }
        }
    }
}
