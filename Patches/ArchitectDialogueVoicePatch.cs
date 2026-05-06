#nullable enable
using AnimaleseTheSpire2.Scripts;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace AnimaleseTheSpire2.Patches;

[HarmonyPatch(typeof(TheArchitect), "ShowSpeechBubble")]
public static class ArchitectDialogueVoicePatch
{
    private static readonly AccessTools.FieldRef<TheArchitect, NSpeechBubbleVfx?> SpeechBubbleRef =
        AccessTools.FieldRefAccess<TheArchitect, NSpeechBubbleVfx?>("_speechBubble");

    public static void Postfix(TheArchitect __instance, AncientDialogueLine line)
    {
        var lineText = line.LineText;
        var speechBubble = SpeechBubbleRef(__instance);
        if (lineText == null || speechBubble == null)
        {
            return;
        }

        AnimaleseVoicePlayer.TryPlay(lineText.GetFormattedText(), speechBubble);
    }
}
