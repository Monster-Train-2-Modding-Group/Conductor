using System;
using System.Collections.Generic;
using System.Text;

namespace Conductor.CardTraits
{
    public class CardTraitReturnEquipmentIfReequipped : CardTraitState
    {
        public override PropDescriptions CreateEditorInspectorDescriptions()
        {
            return new PropDescriptions()
            {
                [CardTraitFieldNames.ParamInt.GetFieldName()] = new PropDescription("CardPile to return to", "", typeof(CardPile))
            };
        }

        public CardPile GetCardPile()
        {
            return (CardPile) GetParamInt();
        }
    }
}
