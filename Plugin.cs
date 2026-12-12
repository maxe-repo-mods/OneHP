using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace OneHP;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public class Plugin : BaseUnityPlugin
{
    private const string PluginGuid = "maxenterme.OneHP";
    private const string PluginName = "OneHP";
    private const string PluginVersion = "1.2.0";

    internal static Plugin Instance { get; private set; } = null!;
    internal new static ManualLogSource Logger => Instance._logger;
    private ManualLogSource _logger => base.Logger;

    internal static ConfigEntry<bool> Enabled = null!;
    internal static ConfigEntry<int> MaxHealth = null!;
    internal static ConfigEntry<string> PlayerMaxHealth = null!;
    internal static ConfigEntry<bool> ApplyToUnlistedPlayers = null!;
    internal static ConfigEntry<bool> RemoveHealthPacksFromShop = null!;
    internal static ConfigEntry<bool> RemoveHealthUpgradesFromShop = null!;

    private void Awake()
    {
        Instance = this;

        Enabled = Config.Bind(
            "General", "Enabled", true,
            "Force max health on players according to the settings below (host only)."
        );
        MaxHealth = Config.Bind(
            "General", "MaxHealth", 1,
            new ConfigDescription("Max health forced on unlisted players when ApplyToUnlistedPlayers is enabled", new AcceptableValueRange<int>(1, 100))
        );
        PlayerMaxHealth = Config.Bind(
            "General", "PlayerMaxHealth", "",
            "Per-player max health as Name=Health;Name=Health. In-game player names are compared ignoring case and surrounding spaces. Health is clamped to 1-100. Listed players always get their value when enabled."
        );
        ApplyToUnlistedPlayers = Config.Bind(
            "General", "ApplyToUnlistedPlayers", true,
            "True: unlisted players get MaxHealth (same as before). False: unlisted players are left alone (handicap mode)."
        );

        RemoveHealthPacksFromShop = Config.Bind(
            "Shop", "RemoveHealthPacks", true,
            "Do not stock health packs in the shop (host only; applies to all players)."
        );
        RemoveHealthUpgradesFromShop = Config.Bind(
            "Shop", "RemoveHealthUpgrades", true,
            "Do not stock health upgrades in the shop (host only; applies to all players)."
        );

        new Harmony(PluginGuid).PatchAll(typeof(Plugin).Assembly);
        Logger.LogInfo($"{PluginName} v{PluginVersion} loaded!");
    }
}
