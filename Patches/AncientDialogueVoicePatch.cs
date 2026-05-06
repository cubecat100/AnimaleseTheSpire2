#nullable enable
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Nodes.Events;
using AnimaleseTheSpire2.Scripts;

namespace AnimaleseTheSpire2.Patches;

[HarmonyPatch(typeof(NAncientDialogueLine), nameof(NAncientDialogueLine.PlaySfx))]
public static class AncientDialogueVoicePatch
{
    private static readonly AccessTools.FieldRef<NAncientDialogueLine, AncientDialogueLine?> LineRef =
        AccessTools.FieldRefAccess<NAncientDialogueLine, AncientDialogueLine?>("_line");

    public static bool Prefix(NAncientDialogueLine __instance)
    {
        var line = LineRef(__instance);
        if (line == null || line.Speaker != AncientDialogueSpeaker.Ancient)
        {
            return true;
        }

        var lineText = line.LineText;
        if (lineText == null)
        {
            return true;
        }

        var text = lineText.GetFormattedText();
        if (AnimaleseVoicePlayer.TryPlay(text, __instance) == false)
        {
            return true;
        }

        return false;
    }
}
