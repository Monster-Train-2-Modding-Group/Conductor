using Conductor.Extensions;
using Conductor.Triggers;
using ShinyShoe;
using System.Collections;

namespace Conductor.StatusEffects
{
    public sealed class StatusEffectInterceptorState : StatusEffectState
    {
        //int counter = 0;
        int damage = 0;

        public override bool TestTrigger(InputTriggerParams inputTriggerParams, OutputTriggerParams outputTriggerParams, ICoreGameManagers coreGameManagers)
        {
            var associatedCharacter = GetAssociatedCharacter();
            var attacked = inputTriggerParams.attacked;
            Plugin.Logger.LogError($"{inputTriggerParams.GetTriggerStage()} {StatusEffectTriggerStages.OnPreTeamUnitDamaged} {StatusEffectTriggerStages.OnTeamUnitBeingDamaged}");
            if (inputTriggerParams.GetTriggerStage() != StatusEffectTriggerStages.OnPreTeamUnitDamaged && inputTriggerParams.GetTriggerStage() != StatusEffectTriggerStages.OnTeamUnitBeingDamaged)
                Plugin.Log(System.Environment.StackTrace);
            if (attacked == associatedCharacter)
                return false;
            Plugin.Logger.LogError("not same character");
            if (attacked.GetTeamType() != associatedCharacter.GetTeamType())
                return false;
            Plugin.Logger.LogError("same team");
            if (!(inputTriggerParams.damage > 0 &&
                (inputTriggerParams.damageType == Damage.Type.DirectAttack || inputTriggerParams.damageType == Damage.Type.Trample ||
                (inputTriggerParams.damageSourceCard?.IsUnitAbility() == true))))
                return false;
            Plugin.Logger.LogError("damage and damage type");
            if (attacked.GetCurrentRoomIndex() != associatedCharacter.GetCurrentRoomIndex())
                return false;
            Plugin.Logger.LogError("same room");
            var room = attacked.GetCurrentRoom();
            // Frontmost unit with this status effect. Must be this character.
            using (GenericPools.GetList<CharacterState>(out var list))
            {
                room.AddCharactersToList(list, attacked.GetTeamType());
                for (int i = 0; i < attacked.GetSpawnPoint().GetIndexInRoom(); i++)
                {
                    var character = list[i];
                    if (character.HasStatusEffect(GetStatusId()))
                    {
                        if (character != associatedCharacter)
                            return false;
                        Plugin.Logger.LogError("has status");
                        break;
                    }
                }
            }


            // Before PreFlatDamageIncrease
            // Record damage before pyregel.
            if (inputTriggerParams.GetTriggerStage() == StatusEffectTriggerStages.OnPreTeamUnitDamaged)
            {
                damage = inputTriggerParams.damage;
                Plugin.Logger.LogError($"damage to deal {damage}");
                return true;
            }
            else if (inputTriggerParams.GetTriggerStage() == StatusEffectTriggerStages.OnTeamUnitBeingDamaged)
            {
                // Before OnPreAttacked
                // Need to do this here otherwise CardEffectDamage may misreport that the unit will die.
                outputTriggerParams.damage = 0;
                Plugin.Logger.LogError($"negating damage - damage to deal {damage} {inputTriggerParams.damage}");
                if (damage != inputTriggerParams.damage)
                    Plugin.Log(System.Environment.StackTrace);
                return true;
            }
            return false;
        }

        protected override IEnumerator OnTriggered(InputTriggerParams inputTriggerParams, OutputTriggerParams outputTriggerParams, ICoreGameManagers coreGameManagers)
        {
            if (inputTriggerParams.GetTriggerStage() != StatusEffectTriggerStages.OnTeamUnitBeingDamaged)
                yield break;

            Plugin.Logger.LogError($"forwarding {damage} {inputTriggerParams.damage} to {GetAssociatedCharacter()}");
            yield return coreGameManagers.GetCombatManager().ApplyDamageToTarget(damage, GetAssociatedCharacter(), new CombatManager.ApplyDamageToTargetParameters
            {
                damageType = inputTriggerParams.damageType,
                playedCard = inputTriggerParams.damageSourceCard,
                selfTarget = inputTriggerParams.attacker,
                affectedVfx = GetSourceStatusEffectData()?.GetOnAffectedVFX(),
                relicState = inputTriggerParams.suppressingRelic
            });

            damage = 0;
        }
    }
}
