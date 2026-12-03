using Conductor.Extensions;
using Conductor.Triggers;
using HarmonyLib;
using ShinyShoe;
using System.Collections;
using System.Reflection;
using System.Reflection.Emit;
using static StatusEffectState;

namespace Conductor.Patches
{
    [HarmonyPatch(typeof(CharacterState), "CalcAttackedDamage")]
    public static class CalcAttackedDamage_TriggerStageAttackedTeamPatches
    {
        static readonly List<CharacterState> cachedRoomTargets = [];
        public static void BeforeTestTriggerStatusEffects(
            StatusEffectData.TriggerStage triggerStage,
            CharacterState characterState,
            StatusEffectState.InputTriggerParams inputTriggerParams,
            StatusEffectState.OutputTriggerParams outputTriggerParams)
        {
            if (triggerStage == StatusEffectData.TriggerStage.OnPreFlatDamageIncrease)
            {
                cachedRoomTargets.Clear();
                characterState.GetCurrentRoom()?.AddCharactersToList(cachedRoomTargets, characterState.GetTeamType());
                foreach (var character in cachedRoomTargets)
                {
                    StatusEffectManager.Instance.TestTriggerStatusEffects(StatusEffectTriggerStages.OnPreTeamUnitDamaged, character, inputTriggerParams, outputTriggerParams);
                }
            }
            else if (triggerStage == StatusEffectData.TriggerStage.OnPreAttacked)
            {
                foreach (var character in cachedRoomTargets)
                {
                    StatusEffectManager.Instance.TestTriggerStatusEffects(StatusEffectTriggerStages.OnTeamUnitBeingDamaged, character, inputTriggerParams, outputTriggerParams);
                }
            }
        }

        public static void AfterTestAllTriggerStatusEffects(
            StatusEffectState.InputTriggerParams inputTriggerParams,
            StatusEffectState.OutputTriggerParams outputTriggerParams)
        {
            foreach (var character in cachedRoomTargets)
            {
                StatusEffectManager.Instance.TestTriggerStatusEffects(StatusEffectTriggerStages.OnTeamUnitDamaged, character, inputTriggerParams, outputTriggerParams);
            }
            cachedRoomTargets.Clear();
        }

        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il)
        {
            MethodInfo targetMethod = AccessTools.Method(
                typeof(StatusEffectManager),
                nameof(StatusEffectManager.TestTriggerStatusEffects),
                [
                    typeof(StatusEffectData.TriggerStage),
                    typeof(CharacterState),
                    typeof(StatusEffectState.InputTriggerParams),
                    typeof(StatusEffectState.OutputTriggerParams)
                ]);

            MethodInfo targetMethod2 = AccessTools.Method(
                typeof(RelicManager),
                nameof(RelicManager.ApplyDamageAdjustmentAfterStatusEffects),
                [
                    typeof(StatusEffectState.InputTriggerParams),
                    typeof(StatusEffectState.OutputTriggerParams)
                ]
            );

            MethodInfo hookMethod = AccessTools.Method(
                typeof(CalcAttackedDamage_TriggerStageAttackedTeamPatches),
                nameof(BeforeTestTriggerStatusEffects));

            MethodInfo hookMethod2 = AccessTools.Method(
                typeof(CalcAttackedDamage_TriggerStageAttackedTeamPatches),
                nameof(AfterTestAllTriggerStatusEffects));

            CodeInstruction? constant = null;
            foreach (CodeInstruction instruction in instructions)
            {
                if (instruction.opcode == OpCodes.Ldc_I4_S)
                    constant = instruction;

                if (instruction.Calls(targetMethod))
                {
                    yield return constant!;
                    yield return new CodeInstruction(OpCodes.Ldarg_0);
                    yield return new CodeInstruction(OpCodes.Ldloc_0);
                    yield return new CodeInstruction(OpCodes.Ldloc_1);
                    yield return new CodeInstruction(OpCodes.Call, hookMethod);
                }
                else if (instruction.Calls(targetMethod2))
                {
                    yield return new CodeInstruction(OpCodes.Ldloc_0);
                    yield return new CodeInstruction(OpCodes.Ldloc_1);
                    yield return new CodeInstruction(OpCodes.Call, hookMethod2);
                }

                yield return instruction;
            }
        }
    }

    [HarmonyPatch(typeof(StatusEffectManager), nameof(StatusEffectManager.TestTriggerStatusEffects))]
    public static class TestTriggerStatusEffects_RecordTriggerStage_Patch
    {
        public static void Prefix(StatusEffectData.TriggerStage triggerStage)
        {
            StatusEffectInputTriggerParamsExtensions.CurrentTriggerStage = triggerStage;
        }
    }

    [HarmonyPatch(typeof(StatusEffectManager), nameof(StatusEffectManager.TriggerStatusEffectOnUnit))]
    public static class TriggerStatusEffectOnUnit_RecordTriggerStage_Patch
    {
        public static void Prefix(StatusEffectData.TriggerStage triggerStage)
        {
            StatusEffectInputTriggerParamsExtensions.CurrentTriggerStage = triggerStage;
        }

       /* public static void Postfix()
        {
            StatusEffectInputTriggerParamsExtensions.CurrentTriggerStage = null;
        }*/
    }

    [HarmonyPatch(typeof(StatusEffectManager), nameof(StatusEffectManager.TriggerStatusEffectOnUnit))]
    public static class TriggerStatusEffectOnUnit_Intercept_Patch
    {
        public static void Postfix(StatusEffectManager __instance, ref IEnumerator __result, StatusEffectData.TriggerStage triggerStage, CharacterState characterState, StatusEffectState.InputTriggerParams inputTriggerParams, StatusEffectState.OutputTriggerParams outputTriggerParams, bool runTriggerQueue)
        {
            if (triggerStage == StatusEffectData.TriggerStage.OnPreFlatDamageIncrease)
            {
                __result = WrapTrigger(
                    __instance,
                    __result,
                    characterState,
                    inputTriggerParams,
                    outputTriggerParams,
                    runTriggerQueue,
                    beforeStage: StatusEffectTriggerStages.OnPreTeamUnitDamaged,
                    afterStage: null
                );
            }
            else if (triggerStage == StatusEffectData.TriggerStage.OnPreAttacked)
            {
                __result = WrapTrigger(
                    __instance,
                    __result,
                    characterState,
                    inputTriggerParams,
                    outputTriggerParams,
                    runTriggerQueue,
                    beforeStage: StatusEffectTriggerStages.OnTeamUnitBeingDamaged,
                    afterStage: null
                );
            }
            else if (triggerStage == StatusEffectData.TriggerStage.OnPreAttackedTenacious)
            {
                __result = WrapTrigger(
                    __instance,
                    __result,
                    characterState,
                    inputTriggerParams,
                    outputTriggerParams,
                    runTriggerQueue,
                    beforeStage: null,
                    afterStage: StatusEffectTriggerStages.OnTeamUnitDamaged
                );
            }
        }

        private static IEnumerator WrapTrigger(
                StatusEffectManager manager,
                IEnumerator originalCoroutine,
                CharacterState damagedUnit,
                StatusEffectState.InputTriggerParams inputParams,
                StatusEffectState.OutputTriggerParams outputParams,
                bool runTriggerQueue,
                StatusEffectData.TriggerStage? beforeStage,
                StatusEffectData.TriggerStage? afterStage)
        {
            if (beforeStage.HasValue)
            {
                yield return RunTeamTriggers(manager, beforeStage.Value, damagedUnit, inputParams, outputParams, runTriggerQueue);
            }

            while (originalCoroutine.MoveNext())
            {
                yield return originalCoroutine.Current;
            }

            if (afterStage.HasValue)
            {
                yield return RunTeamTriggers(manager, afterStage.Value, damagedUnit, inputParams, outputParams, runTriggerQueue);
            }
        }

        private static IEnumerator RunTeamTriggers(
                StatusEffectManager manager,
                StatusEffectData.TriggerStage stage,
                CharacterState characterState,
                StatusEffectState.InputTriggerParams inputParams,
                StatusEffectState.OutputTriggerParams outputParams,
                bool runTriggerQueue)
        {
            using (GenericPools.GetList<CharacterState>(out var list))
            {
                characterState.GetCurrentRoom()?.AddCharactersToList(list, characterState.GetTeamType());
                foreach (var character in list)
                {
                    yield return manager.TriggerStatusEffectOnUnit(
                            stage,
                            character,
                            inputParams,
                            outputParams,
                            runTriggerQueue);
                }
            }

        }
    }
}
