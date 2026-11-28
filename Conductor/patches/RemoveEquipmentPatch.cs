using Conductor.CardTraits;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace Conductor.Patches
{
    [HarmonyPatch(typeof(CharacterState), nameof(CharacterState.RemoveEquipment))]
    static class RemoveEquipmentPatch
    {
        public static void Postfix(CardState equipmentCard, ICoreGameManagers coreGameManagers)
        {
            if (equipmentCard.TryGetTraitState<CardTraitReturnEquipmentIfReequipped>(out var trait))
            {
                coreGameManagers.GetCardManager().ChangeStandbyCondition(equipmentCard, new RemoveFromStandByCondition(() => trait.GetCardPile()));
            }
        }
    }
}
