using BepInEx;
using BepInEx.Logging;
using SlidingCompanyParticlePatch.Patches;

namespace SlidingCompanyParticlePatch;

[BepInDependency("CoddingCat.SlidingCompany")]
[BepInPlugin(MyPluginInfo.Id, MyPluginInfo.Name, MyPluginInfo.Version)]
[BepInProcess("Lethal Company.exe")]
public class Plugin : BaseUnityPlugin
{
    internal static ManualLogSource Log { get; private set; } = null!;

    private void Awake()
    {
        Log = Logger;

        ApplyPatches();
        Log.LogInfo($"{MyPluginInfo.Name} {MyPluginInfo.Version} loaded and patched EmitDust()");
    }

    private void ApplyPatches()
    {
        On.PlayerSlide.EmitDust += EmitDustOverridePatch.EmitDustPatch;
    }
}
