using System.Collections;

namespace Conductor.RoomModifiers
{
    public sealed class RoomStateAddStatusEffectOnStatusAppliedSelf : RoomStateModifierBase, IRoomStateOnStatusEffectAppliedModifier, IRoomStateModifier, ILocalizationParamInt, ILocalizationParameterContext, IRoomStateOnCharacterTriggerModifier
    {
        private static int trackingIdCounter;

        private int thisInstTrackingId;

        private int bonusStackCount;

        private readonly List<StatusEffectStackData> statusEffects = [];

        private readonly CharacterState.AddStatusEffectParams addStatusEffectParams = new();

        public override void Initialize(RoomModifierData roomModifierData, SaveManager saveManager)
        {
            base.Initialize(roomModifierData, saveManager);
            thisInstTrackingId = ++trackingIdCounter;
            bonusStackCount = roomModifierData.GetParamInt();
            StatusEffectStackData[] paramStatusEffects = roomModifierData.GetParamStatusEffects() ?? [];
            foreach (StatusEffectStackData statusEffectStackData in paramStatusEffects)
            {
                StatusEffectStackData statusEffectStackData2 = new()
                {
                    statusId = statusEffectStackData.statusId,
                    count = statusEffectStackData.count
                };
                statusEffects.Add(statusEffectStackData2);
            }
        }

        public void OnStatusEffectAppliedModification(CharacterState affectedCharacter, string statusId, CharacterState.AddStatusEffectParams addStatusEffectParams, ICoreGameManagers coreGameManagers)
        {
            if (addStatusEffectParams.spawnEffect || addStatusEffectParams.fromRoomModifier || !affectedCharacter.GetRoomStateModifiers().Contains(this))
            {
                return;
            }
            CombatManager combatManager = coreGameManagers.GetCombatManager();
            foreach (StatusEffectStackData statusEffect in statusEffects)
            {
                if (statusEffect.statusId == statusId)
                {
                    combatManager.QueueTrigger(affectedCharacter, CharacterTriggerData.Trigger.OnQueuedStatusEffectToAdd, null, canAttackOrHeal: true, canFireTriggers: true, new CharacterState.FireTriggersData
                    {
                        paramString = statusId,
                        paramInt = bonusStackCount,
                        paramInt2 = thisInstTrackingId
                    });
                }
            }
        }

        public IEnumerator ApplyCharacterTriggerModification(CharacterTriggerData.Trigger trigger, CharacterState affectedCharacter, CharacterState.FireTriggersData? fireTriggersData, ICoreGameManagers coreGameManagers)
        {
            if (trigger == CharacterTriggerData.Trigger.OnQueuedStatusEffectToAdd && fireTriggersData != null && fireTriggersData.paramInt2 == thisInstTrackingId)
            {
                addStatusEffectParams.fromRoomModifier = true;
                affectedCharacter.AddStatusEffect(fireTriggersData.paramString, fireTriggersData.paramInt, addStatusEffectParams);
            }
            yield break;
        }
    }

}
