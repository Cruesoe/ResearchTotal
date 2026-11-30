using HarmonyLib;
using RimWorld;
using Verse;

namespace ResearchTotal
{
    [HarmonyPatch(typeof(ResearchProjectDef), "get_Cost")]
    [HarmonyPriority(Priority.Last)]
    public static class Patch_ResearchProjectDef_Cost
    {
        public static void Postfix(ResearchProjectDef __instance, ref float __result)
        {
            float scaled = ResearchTotalEngine.GetScaledCost(__instance);
            if (scaled > 0f)
            {
                __result = scaled;
            }
        }
    }
}
