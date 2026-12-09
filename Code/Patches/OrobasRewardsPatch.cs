using System;
using System.Collections.Generic;
using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using STS2mod.Code.Relics;

namespace STS2mod.Code.Patches;

// Add the new relic to the third Orobas reward pool, leaving all vanilla
// choices intact. This affects the native Orobas encounter only.
[HarmonyPatch(typeof(Orobas), "get_OptionPool3")]
internal static class OrobasRewardsPatch
{
    private static readonly MethodInfo? RelicOptionMethod =
        AccessTools.DeclaredMethod(
            typeof(AncientEventModel),
            "RelicOption",
            new[] { typeof(RelicModel), typeof(string) });

    private static void Postfix(Orobas __instance, ref List<EventOption> __result)
    {
        if (RelicOptionMethod is null)
        {
            GD.PushWarning("[STS2mod] Orobas RelicOption API unavailable.");
            return;
        }

        RelicModel relic = ModelDb.Relic<ChaosRevelation>().ToMutable();
        EventOption? option = RelicOptionMethod.Invoke(
            __instance, new object[] { relic, "INITIAL" }) as EventOption;

        if (option is not null)
            __result.Add(option);
    }
}
