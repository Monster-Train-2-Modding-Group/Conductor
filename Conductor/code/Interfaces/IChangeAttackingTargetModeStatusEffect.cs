using System;
using System.Collections.Generic;
using System.Text;

namespace Conductor.Interfaces
{
    [Obsolete("Use IStatusEffectChangeAttackingTargetMode instead. This interface no longer functions and will be completely removed on 12/31/2026.")]
    public interface IChangeAttackingTargetModeStatusEffect
    {
        /// <summary>
        /// Precedence between vanilla effects (0: Overrides Sweep, 1: Overrides Sniper)
        /// </summary>
        public int Precedence { get; }
        /// <summary>
        /// General Priority (tiebreaker for mods) the lower the value the higher the priority (for best coordination among mods pick a random number)
        /// </summary>
        public int Priority { get; }
        /// <summary>
        /// Target Mode to use
        /// </summary>
        public TargetMode TargetMode { get; }
    }

    /// <summary>
    /// Interface to make a status effect that changes the attacking target mode.
    /// </summary>
    public interface IStatusEffectChangeAttackingTargetMode
    {
        /// <summary>
        /// Precedence between vanilla effects (0: Overrides Sweep, 1: Overrides Sniper)
        /// </summary>
        public int Precedence { get; }
        /// <summary>
        /// General Priority (tiebreaker for mods) the lower the value the higher the priority (for best coordination among mods pick a random number)
        /// </summary>
        public int Priority { get; }
        /// <summary>
        /// Target Mode to use
        /// </summary>
        public TargetMode TargetMode { get; }
    }
}
