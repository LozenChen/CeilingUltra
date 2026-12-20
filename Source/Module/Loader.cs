using Celeste.Mod.CeilingUltra.Utils;

namespace Celeste.Mod.CeilingUltra.Module;

internal static class Loader {
    public static void Load() {
        AttributeUtils.Invoke<LoadAttribute>();
    }

    public static void Unload() {
        AttributeUtils.Invoke<UnloadAttribute>();
        HookHelper.Unload();
    }

    public static void Initialize() {
        HookLogs.Clear();
        CeilingUltraModule.Warnings = "";
        AttributeUtils.Invoke<InitializeAtFirstAttribute>();
        AttributeUtils.Invoke<InitializeAttribute>();
        CeilingUltraModule.Instance.SaveSettings();
        foreach (HookData hookData in HookLogs.Keys) {
            if (HookLogs[hookData]) {
                Logger.Log("CeilingUltra", $"{hookData.hook} hook {hookData.methodBase}");
            }
            else {
                CeilingUltraModule.Warnings += $"\n{hookData.hook} fail to hook {hookData.methodBase}";
            }
        }
        if (CeilingUltraModule.Warnings.IsNotNullOrEmpty()) {
            Logger.Log(LogLevel.Warn, "CeilingUltra", CeilingUltraModule.Warnings);
            Celeste.Commands.Log(CeilingUltraModule.Warnings, Microsoft.Xna.Framework.Color.Goldenrod);
        }
        else {
            Logger.Log(LogLevel.Info, "CeilingUltra", "All Hooks Succeed!");
        }
    }

    public static void LoadContent() {
        AttributeUtils.Invoke<LoadContentAttribute>();
    }

    public static Dictionary<HookData, bool> HookLogs = new();

    public struct HookData {
        public string methodBase;
        public string hook;
        public HookData(string methodBase, string hook) {
            this.methodBase = methodBase;
            this.hook = hook;
        }
    }
}