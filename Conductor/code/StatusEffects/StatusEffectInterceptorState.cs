using Conductor.Extensions;
using Conductor.Triggers;
using ShinyShoe;
using System.Collections;

namespace Conductor.StatusEffects
{
    public sealed class StatusEffectInterceptorState : StatusEffectState
    {
        int damage = 0;

        public override bool TestTrigger(InputTriggerParams inputTriggerParams, OutputTriggerParams outputTriggerParams, ICoreGameManagers coreGameManagers)
        {
            var associatedCharacter = GetAssociatedCharacter();
            var attacked = inputTriggerParams.attacked;
            if (attacked == associatedCharacter)
                return false;
            if (attacked.GetTeamType() != associatedCharacter.GetTeamType())
                return false;
            if (!(inputTriggerParams.damage > 0 &&
                (inputTriggerParams.damageType == Damage.Type.DirectAttack || inputTriggerParams.damageType == Damage.Type.Trample ||
                (inputTriggerParams.damageSourceCard?.IsUnitAbility() == true))))
                return false;
            if (attacked.GetCurrentRoomIndex() != associatedCharacter.GetCurrentRoomIndex())
                return false;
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
                        break;
                    }
                }
            }


            // Before PreFlatDamageIncrease
            // Record damage before pyregel (or relevant status effect) increases it
            if (inputTriggerParams.GetTriggerStage() == StatusEffectTriggerStages.OnPreTeamUnitDamaged)
            {
                damage = inputTriggerParams.damage;
                return true;
            }
            else if (inputTriggerParams.GetTriggerStage() == StatusEffectTriggerStages.OnTeamUnitBeingDamaged)
            {
                // Before OnPreAttacked
                // Need to do this here otherwise CardEffectDamage may misreport that the unit will die.
                outputTriggerParams.damage = 0;
                return true;
            }
            return false;
        }

        protected override IEnumerator OnTriggered(InputTriggerParams inputTriggerParams, OutputTriggerParams outputTriggerParams, ICoreGameManagers coreGameManagers)
        {
            if (inputTriggerParams.GetTriggerStage() != StatusEffectTriggerStages.OnTeamUnitBeingDamaged)
                yield break;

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
