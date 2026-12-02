using System;
using System.Collections.Generic;
using System.Text;

namespace Conductor.Triggers
{
    internal static class StatusEffectTriggerStages
    {
        internal static StatusEffectData.TriggerStage OnShift;
        internal static StatusEffectData.TriggerStage OnCardPlayed;
        internal static StatusEffectData.TriggerStage OnPreTeamUnitDamaged;
        internal static StatusEffectData.TriggerStage OnTeamUnitBeingDamaged;
        internal static StatusEffectData.TriggerStage OnTeamUnitDamaged;
    }
}
