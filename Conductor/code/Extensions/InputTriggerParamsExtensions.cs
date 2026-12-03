using System;
using System.Collections.Generic;
using System.Text;

namespace Conductor.Extensions
{
    public static class StatusEffectInputTriggerParamsExtensions
    {
        internal static StatusEffectData.TriggerStage? CurrentTriggerStage;

        /// <summary>
        /// Get the current executing TriggerStage. Useful for complicated status effects that trigger at multiple points.
        /// 
        /// The return value is only valid with TestTrigger/OnTriggered
        /// 
        /// Note that a status effect implementation should not trigger a different status effect trigger stage in its implementation or this will break.
        /// </summary>
        /// <param name="params"></param>
        /// <returns></returns>
        public static StatusEffectData.TriggerStage? GetTriggerStage(this StatusEffectState.InputTriggerParams @params)
        {
            return CurrentTriggerStage;
        }

    }
}
