#nullable enable
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using System;

namespace AnimaleseTheSpire2;

[ModInitializer(nameof(Initialize))]
public static class ModEntry
{
    private static Harmony? _harmony;

    public static void Initialize()
    {
        Log.Warn("[AnimaleseTheSpire2] Initialize");

        try
        {
            _harmony ??= new Harmony("animalese-the-spire-2.mod");
            _harmony.PatchAll();
            Log.Warn("[AnimaleseTheSpire2] Harmony patches applied");
        }
        catch (Exception ex)
        {
            Log.Error($"[AnimaleseTheSpire2] Harmony patch initialization failed: {ex}");
            throw;
        }
    }
}
