## V0.6.2
- Simplified Growth status effect using zeal's implementation as reference. (Removed internal triggers OnGrowthGained and OnGrowthLost)
- Documentation on the wiki is now fully fleshed out (see it at: https://github.com/Monster-Train-2-Modding-Group/Conductor/wiki)
- Add chinese localizations for skewer
- Add RoomStateAddSTatusEffectOnStatusAppliedSelf
- Add RoomStateSelfDamagePerStatusEffectInRoom

## V0.6.1
- Change Evoke to trigger off room abilities (Please note that modders are advised to not change any triggers/effects in the framework if you need to change something make a copy of it AliasTriggerOfType and make your changes. Otherwise changes affect ALL mods using the item and may cause breakages).
- Change visibility of various triggers these were never meant to be public (and reinforces the advice above).
- Remove Obsoleted interface implementations (All released mods were migrated to the new interfaces, if your mod has a custom effect that was broken due to the change please recompile mod and check messages). The interfaces will be completed removed next update.
- Add interceptor (User defends and takes damage for allies behind it from direct attacks and abilities).
- Add replicate (Copies of the unit are summoned when the unit dies).
- Add CardTraitReturnEquipmentIfReequipped. (If on an equipment, when it is replaced the existing equipment card returns to hand).
- PlayerResource can now be configured with a Maximum value.
- New StatusEffectData.TriggerStage(s) on_pre_team_unit_damaged, on_team_unit_being_damaged, on_team_unit_damaged. Triggers for team before PreFlatDamageIncrease/OnPreAttacked, and after OnPreAttackedTenacious respectively.
- Add TargetMode units_behind_self.

## V0.6.0
- Bump version for Punished.
- Fix preview crash when playing a card on a cardless unit.
- Fix triggering on OnHitPatches due to base game code change.

## V0.5.20
- Fix Transpiler patch failure.
- Protect against accessing essences before it is initialized.

## V0.5.19
- No-op for thunderstore
- New nuget package name Conductor.MonsterTrain2
- Fix Obsolete functions. Any Obsolete function/class will be removed in 2 weeks.

## V0.5.18
- Add Status Effect Trigger Stage on_card_played
- Add Sparkles (Deals damage when a spell card is played)
- Remove Steelguard (unused)
- Support for characters,equipment with triggers that can affect multiple floors that could result from a card being played.
- Add CollectCards function for CardTargetSelector
- TargetMode.Hand now sets targetCards to the cards in your hand for effects that use it.

## V0.5.17
- Pierce has been renamed to Skewer (the id is still pierce)
- Added back_in_all_rooms target mode
- Added TrackedValues NumSpecificCard(Played/Drawn/Exhausted/Discarded) which contains the total number of times a specific card was played.
- Added CardAggregateTrackedValueHandler which listens for TrackedValue increments and aggregates the stat across all instances of a specific card.
- Added OnTrackedValueIncremented function to AbstractTrackedValueHandler
- Added ListenToTrackedValues extension function to TrackedValueType 
- Eliminated Frequent debug type logs

## V0.5.16
- Added Hyper (All triggers fire an additional time) -> Interface to implement a similar status effect IStatusEffectModifyTriggerFireCount
- Added CardEffectShuffleDeck
- Added CardEffectScryTargetPile (Keyworded effect - Scry, Scavenge, Exhume, Regurgitate)
- Added Omen (Card plays itself when it is revealed by a Scry)
- Added Oracle (When revealed expand scry's effect)
- Added ICardTraitScryState (make an keyword that interacts with Scry).
- Added CardTraitScalingScryCards (dynamic length scry extender)
- Added Rebound (Card shuffles itself back into the deck when played)
- Added ICardTraitOverrideDiscardEffect which changes the effect when a card with this trait is discarded
- Added Divination trigger (triggers when the deck is shuffled)

## V0.5.15
- Add ParamCardPool To CardEffectRandomDiscardFromCardPile to allow for discarding a specific card.
- Added CardEffectAddTemporaryStatusEffect, CardEffectRequireRoomAbilityActivatedOnItsFloor, and CardEffectAdjustSelectRoomCapacity
- Attuned reads its multiplier from paramInt (0 keeps the game's 5) and shows it in the card text, so a mod can define Attuned 2 or Attuned 10 from JSON.
- Added Flags system for Enabling/Disabling changes (Attuned CardText, Spellchain CardText, Shard Tooltip)
- Fix Pierce Status effect tooltips

## V0.5.14
- Added CardEffectPlayCharacterAnimation (Allows a spell card to play a units animation)
- Added CardEffectSwitchCharacterAnimationModel (Allows switching an animated sprite model variation)
- Added Pierce (Mini-Sweep) that allows attacking the first N units.
- Added N-Units target mode. Target Mode when assigned to a CardEffectNull causes the card to target the first N units (paramInt) or back N units (paramInt+paramBool3)

## V0.5.13
- Added IRewardPreviewProvider for custom rewards that provide variable items.
- Added ICardGiverReward for custom rewards that provide cards
- Added patch fixing Spellchains text for Spellchain with a paramInt > 1

## V0.5.12
- QoL extension functions added to CardUpgradeData/State CharacterData to query essence information.
- Added Utilities.AddInkExternalFunction to bind an external function for Ink stories.

## V0.5.11
- Expanded Unit Essence Support. Added GetSourceEssenceCharacter, IsEssenceUpgrade (Register is now private).
- Mod now uses AssetBundles (Mod should load faster).

## V0.5.10
- Added new TrackedValueType NumUnitsInTargetRoom, NumUnitsOnTrain which gets a count of units matching conditions.

## V0.5.9
- Fix NRE at startup before save data is initialized.

## v0.5.8
- Added ability for mods to have save data.
- Added PlayerResource class
- Added RoomModifierDamagePerAttackModifier

## v0.5.7
- SimpleTrackedValueHandler is now preview aware, now has a preview state and current state.
- AbstractTrackedValueHandler has functions that get called when Previews are enabled/disabled.
- Updated localizations.

## v0.5.6
- Add Utilities.MarkEffectAsADamageEffect
- Add Utilities.MarkEffectAsHealEffect
- Add Utilities.MarkEffectAsStatusGivingEffect

## v0.5.5
- Added Absolve (triggers when a Blight/Scourge is purged)
- Added Vanish (triggers when an Ephemeral card is played or discarded)
- Added Furnish (triggers when a Room is played)
- Added missing Recoil icons.
- Added TriggerOnCardPurged event.

## v0.5.4
- Added Recoil (character takes damage equal to stacks after attacking)
- Added Trinity (genericized version from MT2 modding tutorials)

## v0.5.3
- AbstractTrackedValueHandler now has access to all of the managers.
- Add CardEffectRequireTargetsDestroyed.
- Fox Scaling CardTraits now respect the param_card parameter.
- Fix CardEffectShuffleUnits triggering shift multiple times
- Steelguard removed (Developers made Steelguard an actual status effect, which inactivated Conductor's version).

## v0.5.2
- Steelguard can now be referenced without a mod_reference. Use "steelguard".
- Steelguard now sets damageBlocked.
- Fix steelguard localizations and param substitution.

## v0.5.1
- Fix mistakenly included file
- Ability to create status effects that change the target mode, see IChangeAttackingTargetModeStatusEffect.
- Add fixes for Dormant to work properly.

## v0.5.0
- Fixes for Destiny of the Railforged 2.1
- Add actual steelguard status effect (steelguard is not a true status effect in base game.)
- Add sprite for unused Steelmight status effect.

## v0.4.1
- Remove debug logging.
- Remove Mobilize Trigger code (It is the same as Rally now).
- Internal touchups.

## v0.4.0
- Fixes for Destiny of the Railforged.

## v0.3.2
- Add Binder trigger.
- Add ability to associate a sound cue with a custom Damage.Type

## v0.3.1
- Just more logging.

## v0.3.0
- Breaking change: Conductor.Interfaces.ITrackedValueHandler is private, users should switch to inheriting Conductor.TrackedValues.AbstractTrackedValueHandler
- Breaking change: Conductor.Interfaces.CharacterTargetSelector and Conductor.Interfaces.CardTargetSelector moved to Conductor.TargetModes namespace.
- Ability to create ClassMechanicHUDs.

## v0.2.9
- Ability to alias or combine triggers.
- Added CardEffectEnchant and AfterSpawnBetterEnchant triggers
- Added Brambles status effect
- Added Utilities.AddCardEffectDisplay for a CardEffect to replace a trigger icon.
- Allowed AllowTriggerToFirePreCharacterTriggerStatus to be called on Vanilla Triggers.

## v0.2.8
- Fix Heroic status dealing double the effects damage.

## v0.2.7
- Fix on_shift not being present as an identifier
- Fix on_shift not triggering on normal enemy ascending.

## v0.2.6
- Fix Utilities.SetupTraitTooltips assembly is optional.

## v0.2.5
- Just a rebuild against MonsterTrain2 v1.3.1

## v0.2.4
- TargetModes support for Abyssal Prism. Adds ResolvesToSingleTarget to CharacterTargetSelector.
- Essence processing and storage.
- new Status effect Heroic. Allied units have +1 attack for each stack.
- new Status effect Growth. Unit has +1 max health per stack.
- Expose abandoned Piercing status.
- OnShift StatusEffectTriggerStage
- Rounded tooltip edges for tooltip status effect icons

## v0.2.3
- Changed overrideTargetCharacter for FollowUp and Vengeance to the character that was damaged which caused the trigger to fire. The attacking character can still be gotten by last_attacker_character, the damaged character can not. 

## v0.2.2
- Add API for Custom TrackedValues.
- Add TrackedValue BlightsAndScourgesInDeck

## v0.2.1
- Fixed Ambiguous method reference in Utilities.SetupCardEffectTooltips
- Added support for implementing TargetModes.
- Added 11 New TargetModes: (played_card, override_target_character, in_front_of_self, behind_self, around_self, strongest, highest_attack, lowest_attack, highest_attack_all_rooms, lowest_attack_all_rooms, highest_attack_excluding_self)
- Remove unused setter from IConstructStatusArmorModifier
- Add Resonance trigger