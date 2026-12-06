using BepInEx;
using BepInEx.Logging;
using Conductor.CardEffects;
using Conductor.Data.Processors;
using Conductor.Data.Registers;
using Conductor.Enums;
using Conductor.Extensions;
using Conductor.TargetModes;
using Conductor.TrackedValues;
using Conductor.Triggers;
using HarmonyLib;
using I2.Loc;
using MonoMod.Utils;
using Spine;
using System.Reflection;
using TrainworksReloaded.Base;
using TrainworksReloaded.Base.Enums;
using TrainworksReloaded.Base.Extensions;
using TrainworksReloaded.Base.Localization;
using TrainworksReloaded.Base.StatusEffects;
using TrainworksReloaded.Core;
using TrainworksReloaded.Core.Extensions;
using TrainworksReloaded.Core.Interfaces;
using UnityEngine;

namespace Conductor
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    [BepInDependency("TrainworksReloaded.Plugin")]
    public class Plugin : BaseUnityPlugin
    {
        internal static new ManualLogSource Logger = new(MyPluginInfo.PLUGIN_GUID);

        public static void Log(string message)
        {
            var timestamp = DateTime.UtcNow.ToString("HH:mm:ss.ffffff");
            Logger.LogError($"[{timestamp}] {message}");
        }
        private void Initialize()
        {
            Utilities.VanillaFilters.AddRange(Resources.FindObjectsOfTypeAll<CardUpgradeMaskData>().ToDictionary(x => x.name, x => x));
        }

        public void Awake()
        {
            // Plugin startup logic
            Logger = base.Logger;

            var builder = Railhead.GetBuilder();
            builder.Configure(
                MyPluginInfo.PLUGIN_GUID,
                c =>
                {
                    c.AddMergedJsonFile(
                        "json/plugin.json",
                        "json/status_effects/brambles.json",
                        "json/status_effects/construct.json",
                        "json/status_effects/divine_blessing.json",
                        //"json/status_effects/divide.json",
                        "json/status_effects/growth.json",
                        "json/status_effects/heroic.json",
                        "json/status_effects/hex.json",
                        "json/status_effects/hyper.json",
                        "json/status_effects/intangible.json",
                        "json/status_effects/interceptor.json",
                        //"json/status_effects/siege.json",
                        //"json/status_effects/portal.json",

                        "json/status_effects/recoil.json",
                        "json/status_effects/skewer.json",
                        "json/status_effects/smirk.json",
                        "json/status_effects/sparkles.json",
                        "json/status_effects/replicate.json",

                        //"json/status_effects/test.json",
                        "json/status_effects/other_sprites.json",
                        //"json/status_effects/curse.json",
                        "json/effects.json",
                        "json/target_modes.json",
                        "json/traits.json",
                        "json/event_triggers.json",
                        "json/triggers.json",
                        "json/tracked_values.json",
                        "json/status_effect_trigger_stages.json"
                    //, "json/test.json"
                    //,"json/test2.json"
                    );
                }
            );

            Railend.ConfigurePreAction(
                c =>
                {
                    Initialize();
                    c.RegisterSingleton<UnitEssenceProcessor, UnitEssenceProcessor>();
                    c.RegisterSingleton<HudProcessor, HudProcessor>();
                    c.RegisterSingleton<UnitEssenceRegistry, UnitEssenceRegistry>();
                }
            );

            Railend.ConfigurePostAction(
                c =>
                {
                    // Parse Essences.
                    c.GetInstance<UnitEssenceProcessor>().Run();
                    c.GetInstance<HudProcessor>().Run();

                    // Can only do this at this point. Copy the I2Loc term before the localizations are uploaded.
                    if (Flags.ShardStatusTooltipTextIsGeneric)
                    {
                        Utilities.CopyI2LocTerm("StatusEffect_CapturedSoul_CardTooltipText", "StatusEffect_StygianBlessing_CardTooltipText");
                        Utilities.CopyI2LocTerm("StatusEffect_CapturedSoul_CharacterTooltipText", "StatusEffect_StygianBlessing_CharacterTooltipText");
                    }

                    var register = c.GetInstance<IRegister<CardPool>>();
                    Utilities.CardsThatTargetMultipleRooms = register.GetValueOrDefault("CardsThatTargetMultipleRooms");

                    var targetModeRegister = c.GetInstance<TargetModeRegister>();
                    // Migrate in_front_of_self -> unit_in_front_of_self
                    //              behind_self -> unit_behind_self
                    void MigrateTargetMode(string newId, string oldId)
                    {
                        var oldKey = MyPluginInfo.PLUGIN_GUID.GetId(TemplateConstants.TargetModeEnum, oldId);
                        var newKey = MyPluginInfo.PLUGIN_GUID.GetId(TemplateConstants.TargetModeEnum, newId);
                        targetModeRegister[newKey] = targetModeRegister[oldKey];
                    }

                    MigrateTargetMode("in_front_of_self", "unit_in_front_of_self");
                    MigrateTargetMode("behind_self", "unit_behind_self");


                    // TODO Migrate pierce -> skewer Framework looks up status effect by GetStatusId().
                    /*var statusEffectRegister = c.GetInstance<StatusEffectDataRegister>();
                    var srcId = MyPluginInfo.PLUGIN_GUID.GetId(TemplateConstants.StatusEffect, "skewer");
                    var dstId = MyPluginInfo.PLUGIN_GUID.GetId(TemplateConstants.StatusEffect, "pierce");
                    
                    var statusEffectData = statusEffectRegister.GetValueOrDefault(srcId);
                    statusEffectRegister.Add(dstId, statusEffectData!);*/
                }
            );

            Roundhouse.WhenReady(MyPluginInfo.PLUGIN_GUID,
                ctx =>
                {
                    // Wire Implementations of CharacterTriggers
                    CharacterTriggerData.Trigger GetTrigger(string id)
                    {
                        return ctx.GetCharacterTriggerEnum(id);
                    }

                    CharacterTriggers.Absolve = GetTrigger("Absolve").SetToTriggerOnCardPurged(CharacterTriggers.OnPurgedBlightOrScourge);
                    CharacterTriggers.Vanish = GetTrigger("Vanish").SetToTriggerOnCardPlayed(CharacterTriggers.OnEphemeralCardPlayed).SetToTriggerOnCardDiscarded(CharacterTriggers.OnEphemeralCardDiscarded);
                    CharacterTriggers.Vengeance = GetTrigger("Vengeance").SetToTriggerOnCharacterHit(CharacterTriggers.OnAlliedCharacterHit);
                    CharacterTriggers.FollowUp = GetTrigger("FollowUp").SetToTriggerOnCharacterHit(CharacterTriggers.OnOpposingCharacterHitByDirectAttack);
                    CharacterTriggers.Junk = GetTrigger("Junk").SetToTriggerOnCardDiscarded(CharacterTriggers.OnDiscardedAnyCard);
                    CharacterTriggers.Furnish = GetTrigger("Furnish").SetToTriggerOnCardPlayed(CharacterTriggers.OnPlayedRoom);
                    CharacterTriggers.Penance = GetTrigger("Penance").SetToTriggerOnCardPlayed(CharacterTriggers.OnPlayedBlightOrScourge);
                    CharacterTriggers.Accursed = GetTrigger("Accursed").SetToTriggerOnCardPlayed(CharacterTriggers.OnPlayedBlightOrScourge).SetToTriggerOnCardDiscarded(CharacterTriggers.OnDiscardedBlightOrScourge);
                    CharacterTriggers.Resonance = GetTrigger("Resonance").SetToTriggerOnPyreDamage(CharacterTriggers.OnPyreTakeDamage);
                    CharacterTriggers.Evoke = GetTrigger("Evoke").SetToTriggerOnCardPlayed(CharacterTriggers.OnPlayedUnitAbility);
                    CharacterTriggers.AfterSpawnBetterEnchant = GetTrigger("AfterSpawnBetterEnchant").AliasOfTriggerType(CharacterTriggerData.Trigger.AfterSpawnEnchant);
                    CharacterTriggers.OnBuffed = GetTrigger("OnBuffed").SetToTriggerOnStatusEffectAdded(CharacterTriggers.OnGainedABuff).AllowTriggerToFirePreCharacterTriggerStatus();
                    CharacterTriggers.OnDebuffed = GetTrigger("OnDebuffed").SetToTriggerOnStatusEffectAdded(CharacterTriggers.OnGainedADebuff).AllowTriggerToFirePreCharacterTriggerStatus();
                    CharacterTriggers.Binder = GetTrigger("Binder");
                    CharacterTriggers.Divination = GetTrigger("Divination");

                    // Implementation of Encounter is in SpawnBumpTriggerPatches.cs
                    CharacterTriggers.Encounter = GetTrigger("Encounter");

                    // Setup Card Triggers.
                    CardTriggerType GetCardTrigger(string id)
                    {
                        return ctx.GetCardTriggerEnum(id);
                    }
                    // Implementation is in DiscardBasedTriggersPatch.cs
                    CardTriggers.Junk = GetCardTrigger("Junk");

                    // Set sprites for abandoned tech
                    var iconField = AccessTools.Field(typeof(StatusEffectData), "icon");
                    var piercing = StatusEffectManager.Instance.GetStatusEffectDataById("piercing");
                    if (piercing != null && piercing.GetIcon() == null)
                    {
                        iconField.SetValue(piercing, ctx.GetSprite("Piercing"));
                    }
                    var steelmight = StatusEffectManager.Instance.GetStatusEffectDataById("armorattack");
                    if (steelmight != null && steelmight?.GetIcon()?.name == "StatusBlessing")
                    {
                        iconField.SetValue(steelmight, ctx.GetSprite("Steelmight"));
                    }

                    // Trigger Displays
                    Utilities.AddCardEffectDisplay(typeof(Conductor.CardEffects.CardEffectEnchant), ctx.GetSprite("trigger_enchant")!, CharacterTriggerData.DisplayCategory.StateModifier, ColorDisplayData.ColorType.StateModifier);

                    // Target Mode implementation wiring.
                    TargetMode GetTargetMode(string id)
                    {
                        return ctx.GetTargetModeEnum(id);
                    }

                    Enums.TargetModes.PlayedCard = GetTargetMode("played_card").SetTargetModeSelector(new PlayedCard());
                    Enums.TargetModes.OverrideTargetCharacter = GetTargetMode("override_target_character").SetTargetModeSelector(new OverrideTargetCharacter());
                    Enums.TargetModes.InFrontOfSelf = GetTargetMode("in_front_of_self").SetTargetModeSelector(new InFrontOfSelf());
                    Enums.TargetModes.BehindSelf = GetTargetMode("behind_self").SetTargetModeSelector(new BehindSelf());
                    Enums.TargetModes.AroundSelf = GetTargetMode("around_self").SetTargetModeSelector(new AroundSelf());
                    Enums.TargetModes.Strongest = GetTargetMode("strongest").SetTargetModeSelector(new Strongest());
                    Enums.TargetModes.HighestAttack = GetTargetMode("highest_attack").SetTargetModeSelector(new HighestAttack());
                    Enums.TargetModes.LowestAttack = GetTargetMode("lowest_attack").SetTargetModeSelector(new LowestAttack());
                    Enums.TargetModes.HighestAttackAllRooms = GetTargetMode("highest_attack_all_rooms").SetTargetModeSelector(new HighestAttackAllRooms());
                    Enums.TargetModes.LowestAttackAllRooms = GetTargetMode("lowest_attack_all_rooms").SetTargetModeSelector(new LowestAttackAllRooms());
                    Enums.TargetModes.HigestAttackExcludingSelf = GetTargetMode("highest_attack_excluding_self").SetTargetModeSelector(new HighestAttackExcludingSelf());
                    Enums.TargetModes.BackInAllRooms = GetTargetMode("back_in_all_rooms").SetTargetModeSelector(new BackInAllRooms());
                    Enums.TargetModes.NUnits = GetTargetMode("n-units").SetTargetModeSelector(new NUnits());
                    Enums.TargetModes.UnitsBehindSelf = GetTargetMode("units_behind_self").SetTargetModeSelector(new AllUnitsBehindSelf());

                    // TrackedValue implementation wiring.
                    CardStatistics.TrackedValueType GetTrackedValueType(string id)
                    {
                        return ctx.GetTrackedValueTypeEnum(id);
                    }
                    GetTrackedValueType("BlightsAndScourgesInDeck").SetIsValidOutsideBattle().SetTrackedValueGetter(TrackedValueFunctions.CountBlightsAndScourgesInDeck);
                    GetTrackedValueType("NumUnitsInTargetRoom").SetTrackedValueGetter(TrackedValueFunctions.CountUnitsInTargetRoom);
                    GetTrackedValueType("NumUnitsOnTrain").SetTrackedValueGetter(TrackedValueFunctions.CountUnitsOnTrain);
                    GetTrackedValueType("NumSpecificCardDiscarded").SetTrackedValueHandler(new CardAggregateTrackedValueHandler()).ListenToTrackedValues(CardStatistics.TrackedValueType.TimesDiscarded);
                    GetTrackedValueType("NumSpecificCardPlayed").SetTrackedValueHandler(new CardAggregateTrackedValueHandler()).ListenToTrackedValues(CardStatistics.TrackedValueType.TimesPlayed);
                    GetTrackedValueType("NumSpecificCardDrawn").SetTrackedValueHandler(new CardAggregateTrackedValueHandler()).ListenToTrackedValues(CardStatistics.TrackedValueType.TimesDrawn);
                    GetTrackedValueType("NumSpecificCardExhausted").SetTrackedValueHandler(new CardAggregateTrackedValueHandler()).ListenToTrackedValues(CardStatistics.TrackedValueType.TimesExhausted);

                    // Status Effect Trigger Stages
                    StatusEffectData.TriggerStage GetTriggerStage(string id)
                    {
                        return ctx.GetStatusEffectTriggerStageEnum(id);
                    }
                    StatusEffectTriggerStages.OnShift = GetTriggerStage("on_shift");
                    StatusEffectTriggerStages.OnCardPlayed = GetTriggerStage("on_card_played");
                    StatusEffectTriggerStages.OnPreTeamUnitDamaged = GetTriggerStage("on_pre_team_unit_damaged");
                    StatusEffectTriggerStages.OnTeamUnitBeingDamaged = GetTriggerStage("on_team_unit_being_damaged");
                    StatusEffectTriggerStages.OnTeamUnitDamaged = GetTriggerStage("on_team_unit_damaged");

                    // Fix dormant
                    var dormant = StatusEffectManager.Instance.GetStatusEffectDataById("dormant");
                    AccessTools.Field(typeof(StatusEffectData), "triggerStage").SetValue(dormant, StatusEffectData.TriggerStage.OnPreCharacterTrigger);

                    // Additional Setup
                    Utilities.SetupTraitTooltips(Assembly.GetExecutingAssembly());
                    Utilities.SetupCardEffectTooltips(Assembly.GetExecutingAssembly());
                    Utilities.MarkEffectAsStatusGivingEffect(typeof(CardEffectAddStatusEffectUpToMaximum));

                    AuditFrameworkPatches();
                }
            );

            Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

            var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
            harmony.PatchAll();
        }

        internal static void AuditFrameworkPatches()
        {
            foreach (var method in Harmony.GetAllPatchedMethods())
            {
                if (typeof(Plugin).Assembly != method.DeclaringType.Assembly) continue;

                var patches = Harmony.GetPatchInfo(method);
                var patchTargets = string.Join(", ", patches.Prefixes.Concat(patches.Postfixes).Concat(patches.Transpilers)
                           .Select(p => $"{p.owner} ({p.PatchMethod.DeclaringType?.FullName}.{p.PatchMethod.Name})"));

                Logger.LogWarning(
                    $"[Conductor] UNSUPPORTED INTERNAL PATCH DETECTED on '{method.DeclaringType.FullName}.{method.Name}' " +
                    $"applied by: {patchTargets}. " +
                    $"Internal framework methods may change without notice and will break your mod. " +
                    $"ACTION REQUIRED: Remove this HarmonyPatch as changing behavior of this library changes the behavior for all mods that depend on this one. " +
                    $"If there is a specific use-case you desire, a bug found, or wanted feature missing please file an issue in Conductor's github repo " +
                    $"or make a request in the ShinyShoe discord #mt2-modding channel. " +
                    $"Otherwise, if this is a specific effect/trait you are patching, you can make your own local fork of the effect and make changes (preferable to ask for an official change).");
            }
        }
    }
}