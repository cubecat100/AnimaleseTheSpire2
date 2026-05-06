#nullable enable
using AnimaleseTheSpire2.Scripts;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using System.Collections.Generic;

namespace AnimaleseTheSpire2.Patches;

[HarmonyPatch(typeof(FlavorSynchronizer), "CreateEndTurnPingDialogueIfNecessary")]
public static class EndTurnPingDialogueVoicePatch
{
    private static readonly AccessTools.FieldRef<FlavorSynchronizer, Dictionary<Player, NSpeechBubbleVfx>> EndTurnPingDialoguesRef =
        AccessTools.FieldRefAccess<FlavorSynchronizer, Dictionary<Player, NSpeechBubbleVfx>>("_endTurnPingDialogues");

    public static void Postfix(FlavorSynchronizer __instance, Player player)
    {
        if (player?.Creature == null || player.Character == null)
        {
            return;
        }

        if (EndTurnPingDialoguesRef(__instance).TryGetValue(player, out var speechBubble) == false || speechBubble == null)
        {
            return;
        }

        var state = player.Creature.IsDead ? "dead" : "alive";
        var key = $"{player.Character.Id.Entry}.banter.{state}.endTurnPing";
        var text = new LocString("characters", key).GetFormattedText();

        AnimaleseVoicePlayer.TryPlay(text, speechBubble);
    }
}
