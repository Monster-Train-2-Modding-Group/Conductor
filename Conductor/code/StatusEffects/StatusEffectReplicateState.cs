using Conductor.TargetModes;
using HarmonyLib;
using ShinyShoe;
using SickDev.DevConsole.Example;
using System.Collections;
using System.Reflection;
using UnityEngine;

namespace Conductor.StatusEffects
{
    public class StatusEffectReplicateState : StatusEffectState
    {
        private static readonly MethodInfo MonsterManager_GetExcludedCloneStatusEffects = AccessTools.Method(typeof(MonsterManager), "GetExcludedCloneStatusEffects", [typeof(CardState)]);
        private static readonly MethodInfo MonsterManager_RemoveExcludedCloneUpgrades = AccessTools.Method(typeof(MonsterManager), "RemoveExcludedCloneUpgrades", [typeof(CardState), typeof(CardStateModifiers)]);

        public override bool TestTrigger(InputTriggerParams inputTriggerParams, OutputTriggerParams outputTriggerParams, ICoreGameManagers coreGameManagers)
        {
            return true;
        }

        protected override IEnumerator OnTriggered(InputTriggerParams inputTriggerParams, OutputTriggerParams outputTriggerParams, ICoreGameManagers coreGameManagers)
        {
            CharacterState? characterState = (inputTriggerParams.fromEaten ? null : inputTriggerParams.attacked);
            if (characterState == null)
            {
                yield break;
            }

            RoomState room = characterState.GetCurrentRoom(true);
            int roomIndex = room.GetRoomIndex();
            int numSpawns = 0;
            int numCopies = characterState.GetStatusEffectStacks(GetStatusId());
            characterState.RemoveStatusEffect(GetStatusId(), numCopies);
            MonsterManager monsterManager = coreGameManagers.GetMonsterManager();
            HeroManager heroManager = coreGameManagers.GetHeroManager();
            RoomManager roomManager = coreGameManagers.GetRoomManager();
            SaveManager saveManager = coreGameManagers.GetSaveManager();
            CombatManager combatManager = coreGameManagers.GetCombatManager();



            SpawnPoint spawnPoint = characterState.GetSpawnPoint(allowLastKnownSpawnPoint: true);
            if (spawnPoint == null)
            {
                yield break;
            }

            if (characterState.GetTeamType() == Team.Type.Monsters)
            {
                int indexInRoom = spawnPoint.GetIndexInRoom();
                spawnPoint = room.GetMonsterPoint(indexInRoom + 1);
                if (spawnPoint == null)
                {
                    yield break;
                }
            }

            int spawnIndex = 0;
            int num = 0;
            if (characterState.GetTeamType() == Team.Type.Monsters)
            {

                spawnIndex = spawnPoint.GetIndexInRoom();
                int numSpawnPointsPerFloor = saveManager.GetNumSpawnPointsPerFloor(Team.Type.Monsters);
                ;
                using (GenericPools.GetList(out List<CharacterState> list))
                {
                    for (int i = 0; i < spawnIndex; i++)
                    {
                        CharacterState? character = room.GetMonsterPoint(i).GetCharacterState();
                        if (character != null)
                        {
                            list.Add(character);
                        }
                    }
                    num = room.ShiftSpawnPoints(Team.Type.Monsters, spawnIndex);
                    int num2 = 0;
                    for (int j = 0; j < numSpawnPointsPerFloor; j++)
                    {
                        CharacterState? characterState2 = room.GetMonsterPoint(j).GetCharacterState();
                        if (characterState2 != null && list.Contains(characterState2))
                        {
                            num2++;
                        }
                    }
                    spawnIndex = Mathf.Clamp(num2, 0, numSpawnPointsPerFloor - 1);
                    CharacterState? characterState3 = spawnPoint.GetCharacterState();
                    if (characterState3 != null && characterState3.GetHP() <= 0)
                    {
                        characterState3.SetLastKnownSpawnPoint();
                        characterState3.RemoveFromSpawnPoint();
                    }
                }
            }

            for (int i = 0; i < numCopies; i++)
            {
                if (characterState.GetTeamType() == Team.Type.Heroes)
                {
                    CharacterState copyStatsFromCharacter = characterState;
                    yield return heroManager.SpawnHeroInRoom(characterState.GetSourceCharacterData(), roomIndex, null, saveManager.PreviewMode, copyStatsFromCharacter);
                }
                else
                {
                    CardState? cardState = null;
                    Dictionary<string, int>? excludedCloneStatusEffects = null;
                    if (characterState.GetSpawnerCard() != null)
                    {
                        excludedCloneStatusEffects = GetExcludedCloneStatusEffects(monsterManager, characterState.GetSpawnerCard());
                        cardState = CardManager.CopyCardState(characterState.GetSpawnerCard(), coreGameManagers.GetSaveManager(), coreGameManagers.GetAllGameData(), coreGameManagers.GetCardStatistics());
                        RemoveExcludedCloneUpgrades(monsterManager, cardState, cardState.GetCardStateModifiers());
                        RemoveExcludedCloneUpgrades(monsterManager, cardState, cardState.GetTemporaryCardStateModifiers());
                    }
                    yield return monsterManager.CreateMonsterState(characterState.GetSourceCharacterData(), cardState, roomIndex, delegate (CharacterState character)
                    {
                        if (character != null)
                            numSpawns++;
                    }
                    , SpawnMode.SelectedSlot, spawnPoint, null, recruitedUnit: false, null, null, null, isCardless: true, delegate (CharacterState character)
                    {
                        character?.SetIsClone();
                    }, expectToFindSpawnPoint: false);
                }
            }

            if (characterState.GetTeamType() == Team.Type.Heroes && !saveManager.PreviewMode)
            {
                yield return roomManager.HandleRoomUnitOrderPossiblyChanged();
            }
            else if (characterState.GetTeamType() == Team.Type.Monsters && numSpawns > 1 && !saveManager.PreviewMode)
            {
                yield return roomManager.GetRoomUI().CenterCharacters(room);
            }
            if (saveManager.PreviewMode)
            {
                room.ShiftSpawnPoints(characterState.GetTeamType());
                yield return roomManager.HandleRoomUnitOrderPossiblyChanged();
            }
            List<CharacterState> characters = [];
            room.AddCharactersToList(characters, Team.Type.Monsters);
            monsterManager.RefreshCharacterAbilityUI();
            monsterManager.RefreshEquipmentUI();

        }

        private void RemoveExcludedCloneUpgrades(MonsterManager monsterManager, CardState cardState, CardStateModifiers cardStateModifiers)
        {
            MonsterManager_RemoveExcludedCloneUpgrades.Invoke(monsterManager, [cardState, cardStateModifiers]);
        }

        private Dictionary<string, int>? GetExcludedCloneStatusEffects(MonsterManager monsterManager, CardState cardState)
        {
            return MonsterManager_GetExcludedCloneStatusEffects.Invoke(monsterManager, [cardState]) as Dictionary<string, int>;
        }
    }
}
