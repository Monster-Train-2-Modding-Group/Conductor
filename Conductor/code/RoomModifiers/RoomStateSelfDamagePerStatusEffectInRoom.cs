using ShinyShoe;
using UnityEngine;

namespace Conductor.RoomModifiers
{
    public class RoomStateSelfDamagePerStatusEffectInRoom : RoomStateModifierBase, IRoomStateDamageModifier, IRoomStateModifier, ILocalizationParamInt, ILocalizationParameterContext
    {
        private int additionalDamagePerStatusEffect;
        private int statusDamageDivisor;
        StatusEffectStackData[] paramStatusEffects = [];

        public override void Initialize(RoomModifierData roomModifierData, SaveManager saveManager)
        {
            base.Initialize(roomModifierData, saveManager);
            additionalDamagePerStatusEffect = roomModifierData.GetParamInt();
            statusDamageDivisor = Mathf.Max(roomModifierData.GetParamInt2(), 1);
            paramStatusEffects = roomModifierData.GetParamStatusEffects() ?? [];
        }

        public int GetModifiedMagicPowerDamage(ICoreGameManagers coreGameManagers)
        {
            return 0;
        }

        public int GetModifiedAttackDamage(Damage.Type damageType, CharacterState attackerState, bool requestingForCharacterStats, ICoreGameManagers coreGameManagers)
        {
            if (requestingForCharacterStats)
            {
                return GetDynamicInt(attackerState);
            }
            return 0;
        }

        public override int GetDynamicInt(CharacterState characterContext)
        {
            if (characterContext.GetRoomStateModifiers().Contains(this) && characterContext.GetSpawnPoint() != null && characterContext.GetCurrentRoom() != null && AllGameManagers.Instance != null)
            {
                var heroManager = AllGameManagers.Instance.GetHeroManager();
                var monsterManager = AllGameManagers.Instance.GetMonsterManager();
                int selectedRoom = characterContext.GetCurrentRoomIndex();

                int num = 0;
                using (GenericPools.GetList<CharacterState>(out var list))
                {
                    heroManager?.AddCharactersInRoomToList(list, selectedRoom);
                    monsterManager?.AddCharactersInRoomToList(list, selectedRoom);
                    foreach (CharacterState item in list)
                    {
                        StatusEffectStackData[] array = paramStatusEffects;
                        for (int i = 0; i < array.Length; i++)
                        {
                            string statusId = array[i].statusId;
                            num += Mathf.Max(0, item.GetStatusEffectStacks(statusId));
                        }
                    }
                }

                return additionalDamagePerStatusEffect * (num / statusDamageDivisor);
            }
            return 0;
        }
    }
}
