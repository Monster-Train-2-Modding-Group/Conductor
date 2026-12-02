using Conductor.Extensions;
using Conductor.StatusEffects;
using static CardManager;
using static CharacterState;

namespace Conductor.Triggers
{
    internal static class CharacterTriggers
    {
        internal static CharacterTriggerData.Trigger AfterSpawnBetterEnchant;

        /// <summary>
        /// Triggers when any allied unit takes damage from any source.
        /// 
        /// Parameters
        ///   paramInt: Original damage dealt before shields and titanskin.
        ///   paramInt2: DamageType casted to int.
        ///   overrideTargetCharacter: Character who was damaged by the action.
        /// </summary>
        internal static CharacterTriggerData.Trigger Vengeance;
        internal static bool OnAlliedCharacterHit(TriggerOnCharacterHitParams data, out QueueTriggerParams? queueTriggerParams)
        {
            if (data.DamagedCharacter.GetTeamType() == data.Character.GetTeamType())
            {
                queueTriggerParams = new QueueTriggerParams
                {
                    fireTriggersData = new FireTriggersData
                    {
                        // TODO pass the actual amount of damage done.
                        paramInt = data.OriginalDamage,
                        paramInt2 = (int)data.DamageParams.damageType,
                        overrideTargetCharacter = data.DamagedCharacter
                    }
                };
                return true;
            }
            queueTriggerParams = null;
            return false;
        }

        /// <summary>
        /// Triggers when any opposing unit is hit by an allied unit.
        /// Does not include damage from spells or status effects.
        /// 
        /// Parameters
        ///   paramInt: Original damage dealt before shields and titanskin.
        ///   paramInt2: DamageType casted to int.
        ///   overrideTargetCharacter: Character who was damaged by the action.
        /// </summary>
        internal static CharacterTriggerData.Trigger FollowUp;
        internal static bool OnOpposingCharacterHitByDirectAttack(TriggerOnCharacterHitParams data, out QueueTriggerParams? queueTriggerParams)
        {
            // 1. The character damaged is an opposing unit.
            // 2. The damage source has to be from a unit.
            // 3. The character who is being triggered has to be an allied unit.
            // 4. The character being triggered can not be the unit who successfully attacked.
            // 5. The damage must be from a direct attack, trample, or splash (unused) or from a Unit Ability. [this excludes damage from status effects and spells]
            if (data.DamagedCharacter.GetTeamType() != data.Character.GetTeamType() && data.DamageParams.attacker != null && data.DamageParams.attacker.GetTeamType() == data.Character.GetTeamType() && data.Character != data.DamageParams.attacker &&
                (data.DamageParams.damageType == Damage.Type.DirectAttack || data.DamageParams.damageType == Damage.Type.Trample || data.DamageParams.damageType == Damage.Type.Splash || (data.DamageParams.damageSourceCard != null && data.DamageParams.damageSourceCard.IsUnitAbility())) 
                )
            {
                queueTriggerParams = new QueueTriggerParams
                {
                    fireTriggersData = new FireTriggersData
                    {
                        paramInt = data.OriginalDamage,
                        paramInt2 = (int)data.DamageParams.damageType,
                        overrideTargetCharacter = data.DamagedCharacter
                    }
                };
                return true;
            }
            queueTriggerParams = null;
            return false;
        }
        
        /// <summary>
        /// Triggers when any card is discarded by an effect before end of turn.
        /// Parameters
        ///   paramInt: Max Hand Size - Hand size.
        ///   paramInt2: The card's CardType as an int.
        /// </summary>
        internal static CharacterTriggerData.Trigger Junk;
        internal static bool OnDiscardedAnyCard(TriggerOnCardDiscardedParams data, out QueueTriggerParams? triggerQueueData)
        {
            DiscardCardParams discardCardParams = data.DiscardCardParams;
            if (!discardCardParams.wasPlayed || (discardCardParams.triggeredByCard && discardCardParams.discardCard.HasTrait(typeof(CardTraitTreasure))))
            {
                var cardManager = data.CoreGameManagers.GetCardManager();
                triggerQueueData = new QueueTriggerParams
                {
                    fireTriggersData = new FireTriggersData
                    {
                        paramInt = cardManager.GetMaxHandSize() - cardManager.GetNumCardsInHand(),
                        paramInt2 = (int) discardCardParams.discardCard.GetCardType()
                    }
                };
                return true;
            }
            triggerQueueData = null;
            return false;
        }

        /// <summary>
        /// Triggers when a unit encounters another allied unit.
        /// 1. When unit is spawned triggers once per other allied unit.
        /// 2. When unit relocates (up/down floor) triggers once per other allied unit.
        /// 
        /// Parameters
        ///   paramInt: Number of allied units in the room
        ///   paramInt2: 0 if triggered as a result of unit spawning, 1 otherwise.
        ///   overrideTargetCharacter: the other allied unit.
        /// </summary>
        internal static CharacterTriggerData.Trigger Encounter;

        /// <summary>
        /// Triggers when a room card is played.
        /// </summary>
        internal static CharacterTriggerData.Trigger Furnish;
        internal static bool OnPlayedRoom(TriggerOnCardPlayedParams data, out QueueTriggerParams? triggerQueueData)
        {
            var cardType = data.Card.GetCardType();
            if (cardType == CardType.TrainRoomAttachment)
            {
                triggerQueueData = new QueueTriggerParams();
                return true;
            }
            triggerQueueData = null;
            return false;
        }

        /// <summary>
        /// Triggers when a Blight or Scourge is played.
        /// 
        /// Parameters
        ///   paramInt: 1 if the card was a scourge, 0 otherwise.
        ///   paramInt2: always 1.
        /// </summary>
        internal static CharacterTriggerData.Trigger Penance;

        /// <summary>
        /// Triggers when a Blight or Scourge is played or discarded
        /// 
        /// Parameters
        ///   paramInt: 1 if the card was a scourge, 0 otherwise.
        ///   paramInt2: 1 if the card was played, 0 otherwise.
        /// </summary>
        internal static CharacterTriggerData.Trigger Accursed;
        internal static bool OnPlayedBlightOrScourge(TriggerOnCardPlayedParams data, out QueueTriggerParams? triggerQueueData)
        {
            var cardType = data.Card.GetCardType();
            if (cardType == CardType.Blight || cardType == CardType.Junk)
            {
                triggerQueueData = new QueueTriggerParams
                {
                    fireTriggersData = new FireTriggersData
                    {
                        paramInt = cardType == CardType.Blight ? 0 : 1,
                        paramInt2 = 1
                    }
                };
                return true;
            }
            triggerQueueData = null;
            return false;
        }
        internal static bool OnDiscardedBlightOrScourge(TriggerOnCardDiscardedParams data, out QueueTriggerParams? triggerQueueData)
        {
            DiscardCardParams discardCardParams = data.DiscardCardParams;
            CardType cardType = discardCardParams.discardCard.GetCardType();
            if (discardCardParams.triggeredByCard && (cardType == CardType.Blight || cardType == CardType.Junk))
            {
                triggerQueueData = new QueueTriggerParams
                {
                    fireTriggersData = new FireTriggersData
                    {
                        paramInt = cardType == CardType.Blight ? 0 : 1,
                        paramInt2 = 0
                    }
                };
                return true;
            }
            triggerQueueData = null;
            return false;
        }

        internal static CharacterTriggerData.Trigger Absolve;
        internal static bool OnPurgedBlightOrScourge(TriggerOnCardPurgedParams data, out QueueTriggerParams? triggerQueueData)
        {
            CardType cardType = data.Card.GetCardType();
            // Handle ephemeral Blights/Scourges which when played will be purged twice.
            if ((cardType == CardType.Blight || cardType == CardType.Junk) && !data.WasEphemeral)
            {
                triggerQueueData = new QueueTriggerParams
                {
                    fireTriggersData = new FireTriggersData
                    {
                        paramInt = cardType == CardType.Blight ? 0 : 1,
                        paramInt2 = 0
                    }
                };
                return true;
            }
            triggerQueueData = null;
            return false;
        }

        internal static CharacterTriggerData.Trigger Divination;

        internal static CharacterTriggerData.Trigger Binder;
        /// <summary>
        /// Triggers when any ability is used on the floor.
        /// Equipped -> Artificer as Conjure -> Evoke
        /// 
        /// Parameters
        ///   paramInt: 1 if this unit is the one that activated an ability, 0 otherwise.
        ///   paramInt2: 1 if the ability activated was a room ability, 0 otherwise.
        ///   overrideTargetCharacter: Character that activated the ability.
        /// </summary>
        internal static CharacterTriggerData.Trigger Evoke;
        internal static bool OnPlayedUnitAbility(TriggerOnCardPlayedParams data, out QueueTriggerParams? triggerQueueData)
        {            
            if (data.Card.IsAnyAbility())
            {
                triggerQueueData = new QueueTriggerParams
                {
                    fireTriggersData = new FireTriggersData
                    {
                        paramInt = data.Character == data.CharacterThatActivatedAbility ? 1 : 0,
                        paramInt2 = data.Card.IsUnitAbility() ? 0 : 1,
                        overrideTargetCharacter = data.CharacterThatActivatedAbility
                    }
                };
                return true;
            }
            triggerQueueData = null;
            return false;
        }

        internal static CharacterTriggerData.Trigger Resonance;
        internal static bool OnPyreTakeDamage(TriggerOnPyreDamageParams data, out QueueTriggerParams? triggerQueueData)
        {
            // Shouldn't need to do this generally (since it is done when the trigger is fired on the character),
            // but only trigger this trigger if the character has the trigger to begin with
            // Just to save on allocations
            if (data.Character.HasEffectTrigger(Resonance))
            {
                triggerQueueData = new QueueTriggerParams
                {
                    fireTriggersData = new FireTriggersData
                    {
                        // Note not the exact damage done.
                        paramInt = data.Damage,
                        paramInt2 = data.CoreGameManagers.GetPlayerManager().GetTowerHP()
                    }
                };
                return true;
            }

            triggerQueueData = null;
            return false;
        }

        internal static CharacterTriggerData.Trigger Vanish;
        internal static bool OnEphemeralCardPlayed(TriggerOnCardPlayedParams data, out QueueTriggerParams? triggerQueueData)
        {
            // Ephemeral cards get purged twice when played, only trigger off the natural discard.
            if (data.Card.HasTrait(typeof(CardTraitEphemeral)))
            {
                triggerQueueData = new QueueTriggerParams();
                return true;
            }
            triggerQueueData = null;
            return false;
        }
        internal static bool OnEphemeralCardDiscarded(TriggerOnCardDiscardedParams data, out QueueTriggerParams? triggerQueueData)
        {
            triggerQueueData = null;
            DiscardCardParams discardCardParams = data.DiscardCardParams;
            if (discardCardParams.triggeredByCard && (discardCardParams.discardCard.HasTrait(typeof(CardTraitEphemeral))))
            {
                triggerQueueData = new QueueTriggerParams();
                return true;
            }
            triggerQueueData = null;
            return false;
        }

        // The following a Silent event triggers, if using set hideVisualAndIgnoreSilence on all CharacterTriggers.

        /// <summary>
        /// Silent event trigger that fires when a buff is applied to the unit.
        /// 
        /// Parameters:
        ///   paramString: statusId
        ///   paramInt: Number of distinct buffs on unit.
        ///   paramInt2: total number of stacks of statusId
        /// </summary>
        internal static CharacterTriggerData.Trigger OnBuffed;
        internal static bool OnGainedABuff(TriggerOnStatusAddedParams data, out QueueTriggerParams? triggerQueueData)
        {
            if (data.StatusEffectStack.State.GetDisplayCategory() == StatusEffectData.DisplayCategory.Positive)
            {
                triggerQueueData = new QueueTriggerParams
                {
                    fireTriggersData = new FireTriggersData
                    {
                        paramString = data.StatusId,
                        paramInt = data.Character.GetNumberUniqueStatusEffectsInCategory(StatusEffectData.DisplayCategory.Positive, true),
                        paramInt2 = data.StatusEffectStack.Count
                    }
                };
                return true;
            }
            triggerQueueData = null;
            return false;
        }

        /// <summary>
        /// Silent event trigger that fires when a debuff is applied to the unit.
        /// 
        /// Parameters:
        ///   paramString: statusId
        ///   paramInt: Number of distinct debuffs on unit.
        ///   paramInt2: total number of stacks of statusId
        /// </summary>
        internal static CharacterTriggerData.Trigger OnDebuffed;
        internal static bool OnGainedADebuff(TriggerOnStatusAddedParams data, out QueueTriggerParams? triggerQueueData)
        {
            if (data.StatusEffectStack.State.GetDisplayCategory() == StatusEffectData.DisplayCategory.Negative)
            {
                triggerQueueData = new QueueTriggerParams
                {
                    fireTriggersData = new FireTriggersData
                    {
                        paramString = data.StatusId,
                        paramInt = data.Character.GetNumberUniqueStatusEffectsInCategory(StatusEffectData.DisplayCategory.Negative, true),
                        paramInt2 = data.StatusEffectStack.Count
                    }
                };
                return true;
            }
            triggerQueueData = null;
            return false;
        }

        internal static CharacterTriggerData.Trigger OnGrowthGained;
        internal static bool OnGainedGrowth(TriggerOnStatusAddedParams data, out QueueTriggerParams? triggerQueueData)
        {
            if (data.StatusEffectStack.State is StatusEffectGrowthState)
            {
                triggerQueueData = new QueueTriggerParams
                {
                    fireTriggersData = new FireTriggersData
                    {
                        paramString = data.StatusId,
                        paramInt = data.NumStacks,
                        paramInt2 = data.StatusEffectStack.Count
                    }
                };
                return true;
            }
            triggerQueueData = null;
            return false;
        }
        internal static CharacterTriggerData.Trigger OnGrowthLost;
        internal static bool OnLostGrowth(TriggerOnStatusRemovedParams data, out QueueTriggerParams? triggerQueueData)
        {
            if (data.StatusEffectStack.State is StatusEffectGrowthState)
            {
                triggerQueueData = new QueueTriggerParams
                {
                    fireTriggersData = new FireTriggersData
                    {
                        paramString = data.StatusId,
                        paramInt = data.NumStacks,
                        paramInt2 = data.StatusEffectStack.Count
                    }
                };
                return true;
            }
            triggerQueueData = null;
            return false;
        }
    }
}
