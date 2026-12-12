#if BEPINEX

using System.Reflection;
using BepInEx;
using HarmonyLib;

namespace ComputerInterface.Models;

internal class ModListItem {
    private readonly CIConfig _ciConfig;

    public PluginInfo PluginInfo { get; }
    public bool IsSupported { get; }

    public ModListItem(PluginInfo pluginInfo, CIConfig ciConfig) {
        _ciConfig = ciConfig;
        PluginInfo = pluginInfo;
        IsSupported = IsModSupported();
    }

    private bool IsModSupported() {
        MethodInfo onEnable = AccessTools.Method(PluginInfo.Instance.GetType(), "OnEnable");
        MethodInfo onDisable = AccessTools.Method(PluginInfo.Instance.GetType(), "OnDisable");
        return onEnable != null && onDisable != null;
    }

    private void EnableMod() {
        PluginInfo.Instance.enabled = true;
        _ciConfig.RemoveDisabledMod(PluginInfo.Metadata.GUID);
    }

    private void DisableMod() {
        PluginInfo.Instance.enabled = false;
        _ciConfig.AddDisabledMod(PluginInfo.Metadata.GUID);
    }

    public void ToggleMod() {
        if (PluginInfo.Instance.enabled) {
            DisableMod();
        } else {
            EnableMod();
        }
    }
}

#endif