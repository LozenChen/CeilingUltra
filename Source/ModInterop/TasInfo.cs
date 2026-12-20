using Celeste.Mod.CeilingUltra.Gameplay;
using Celeste.Mod.CeilingUltra.Module;
using Celeste.Mod.CeilingUltra.Utils;
using Mono.Cecil.Cil;
using Monocle;
using MonoMod.Cil;

namespace Celeste.Mod.CeilingUltra.ModInterop;

public static class TasInfo {

    [Initialize]

    private static void Initialize() {
        if (ModUtils.GetType("CelesteTAS", "TAS.GameInfo") is { } gameInfo && gameInfo.GetMethodInfo("GetStatuses") is { } method) {
            method.IlHook(il => {
                ILCursor cursor = new ILCursor(il);
                cursor.Index = -1;
                bool success = true;
                if (cursor.TryGotoPrev(ins => ins.MatchLdstr(" "), ins => ins.OpCode == OpCodes.Ldloc_1)) {
                    cursor.MoveAfterLabels();
                    cursor.Emit(OpCodes.Ldloc_1);
                    cursor.Emit(OpCodes.Ldarg_0);
                    cursor.Emit(OpCodes.Ldarg_1);
                    cursor.EmitDelegate(GetStatuses);
                }
                else {
                    success = false;
                }
                "TAS.GameInfo.GetStatuses".LogHookData("Build CeilingUltra TasInfo", success);
            });
        }
    }

    public static void GetStatuses(List<string> orig_list, Level level, Player player) {
        if (!LevelSettings.MainEnabled) {
            return;
        }
        if (!level.Transitioning) {
            List<string> list = new();
            if (player.IsSqueezed()) {
                list.Add("Squeezed");
            }
            if (player.InControl && level.unpauseTimer <= 0f) {
                if (CeilingTechMechanism.CeilingJumpGraceTimer.ToCeilingFrames() is var ceilingCoyote and > 0) {
                    list.Add($"CeilingCoyote({ceilingCoyote})");
                }
                if (CeilingTechMechanism.LeftWallGraceTimer.ToCeilingFrames() is var leftCoyote and > 0) {
                    list.Add($"LeftWallCoyote({leftCoyote})");
                }
                if (CeilingTechMechanism.RightWallGraceTimer.ToCeilingFrames() is var rightCoyote and > 0) {
                    list.Add($"RightWallCoyote({rightCoyote})");
                }
                if (CeilingTechMechanism.OverrideGroundUltraDir.HasValue) {
                    list.Add($"OverrideUltra(Ground)");
                }
                if (CeilingTechMechanism.OverrideCeilingUltraDir.HasValue) {
                    list.Add($"OverrideUltra(Ceiling)");
                }
                if (CeilingTechMechanism.OverrideLeftWallUltraDir.HasValue) {
                    list.Add($"OverrideUltra(LeftWall)");
                }
                if (CeilingTechMechanism.OverrideRightWallUltraDir.HasValue) {
                    list.Add($"OverrideUltra(RightWall)");
                }
            }

            if (list.Count > 0) {
                if (orig_list.Count > 0) {
                    orig_list.Add("\n" + list[0]);
                    orig_list.AddRange(list.Skip(1));
                }
                else {
                    orig_list.AddRange(list);
                }
            }
        }
    }

    private static int ToCeilingFrames(this float timer) {
        if (timer <= 0f) {
            return 0;
        }

        float frames = MathF.Ceiling(timer / Engine.DeltaTime);
        return float.IsInfinity(frames) || float.IsNaN(frames) ? int.MaxValue : (int)frames;
    }
}
