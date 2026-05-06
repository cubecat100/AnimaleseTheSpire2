#nullable enable
using AnimaleseTheSpire2.Scripts;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace AnimaleseTheSpire2.Patches;

[HarmonyPatch(typeof(NMerchantRoom), nameof(NMerchantRoom.FoulPotionThrown))]
public static class FoulPotionDialogueVoicePatch
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var playDialogue = AccessTools.Method(
            typeof(NMerchantButton),
            nameof(NMerchantButton.PlayDialogue),
            [typeof(LocString), typeof(double)]);
        var playVoice = AccessTools.Method(typeof(FoulPotionDialogueVoicePatch), nameof(PlayVoice));
        var pendingInsertion = false;

        foreach (var instruction in instructions)
        {
            yield return instruction;

            if (pendingInsertion && StoresLocalOne(instruction))
            {
                yield return new CodeInstruction(OpCodes.Ldloc_0);
                yield return new CodeInstruction(OpCodes.Ldloc_1);
                yield return new CodeInstruction(OpCodes.Call, playVoice);
                pendingInsertion = false;
                continue;
            }

            if (instruction.Calls(playDialogue))
            {
                pendingInsertion = true;
            }
        }
    }

    private static void PlayVoice(LocString? line, NSpeechBubbleVfx? speechBubble)
    {
        if (line == null || speechBubble == null)
        {
            return;
        }

        AnimaleseVoicePlayer.TryPlay(line.GetFormattedText(), speechBubble);
    }

    private static bool StoresLocalOne(CodeInstruction instruction)
    {
        return instruction.opcode == OpCodes.Stloc_1
            || (instruction.opcode == OpCodes.Stloc_S && instruction.operand is LocalBuilder { LocalIndex: 1 })
            || (instruction.opcode == OpCodes.Stloc && instruction.operand is LocalBuilder { LocalIndex: 1 });
    }
}
