using Conductor.Interfaces;
using DG.Tweening.Core.Easing;
using ShinyShoe;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Conductor.TrackedValues
{
    /// <summary>
    /// A Player Resource, similar to DragonsHoard and Devotion/Monolith.
    /// 
    /// This class represents a global variable that should be used with the TrackedValue system,
    /// its value is tracked throughout the entire run. The class does not keep track of the
    /// value for the different EntryDurations however. It is just a total of a stat that you have
    /// and can spend. 
    /// 
    /// As of 0.6.1 a maximum cap can be assigned at creation time, however, this maximum can not be changed
    /// once created. If you need a maximum that can change, recommended to subclass and override GetMaximum.
    /// 
    /// This class is also Serialiable and must be registered with the SaveDataRegistry after creation.
    /// 
    /// Once associated with a TrackedValue, you should let CardStatistics manage the stat.
    /// If you need to increment the stat you can do so with a call to CardStatistics.IncrementStat.
    /// 
    /// Optionally, but recommended to call CardStatistics.OnPlayerResourceChanged on cards in hand
    /// and Active Monster's spawner cards (see CardManager.OnDragonsHoardChanged / MonsterManager.OnDragonsHoardChanged)
    /// The function is not called for you automatically as it is a coroutine function.
    /// </summary>
    public class PlayerResource : AbstractTrackedValueHandler, ISaveData
    {
        protected int current = 0;
        protected int preview = 0;
        protected readonly int maximum = Int32.MaxValue;
        protected readonly ClassData? associatedClass;

        protected int ActiveStat => (SaveManager != null && SaveManager.PreviewMode) ? preview : current;
        private readonly string key;
        public string Key => key;

        /// <summary>
        /// Creates a PlayerResource with no maximum cap of it.
        /// </summary>
        /// <param name="saveDataKey">SaveData key (must be unique)</param>
        /// <param name="associatedClass">Clan for which the Resource is associated with.</param>
        public PlayerResource(string saveDataKey, ClassData? associatedClass = null)
        {
            this.key = saveDataKey;
            this.associatedClass = associatedClass;
        }

        /// <summary>
        /// Creates a PlayerResource with a hard cap that can't be changed.
        /// If you require things that increase the maximum cap (like a specific relic effect)
        /// You should inherit from this class and override GetMaximum.
        /// Note that the maximum is not serialized, if you need to serialize it then override the ISaveData methods.
        /// </summary>
        /// <param name="maximum">Maximum amount of the resource.</param>
        /// <param name="saveDataKey">SaveData key (must be unique)</param>
        /// <param name="associatedClass">Clan for which the Resource is associated with.</param>
        public PlayerResource(int maximum, string saveDataKey, ClassData? associatedClass = null)
        {
            this.maximum = maximum;
            this.key = saveDataKey;
            this.associatedClass = associatedClass;
        }

        /// <summary>
        /// Get the value for this tracked value in current game calculating mode.
        /// </summary>
        /// <param name="statValueData">StatValueData object.</param>
        /// <returns>Current value of the tracked value for the specified StatValueData.</returns>
        public override int GetValue(CardStatistics.StatValueData statValueData)
        {
            return ActiveStat;
        }

        /// <summary>
        /// Gets the stat value for ThisTurn.
        /// </summary>
        /// <param name="preview">Get the current stat as of a game preview instead.</param>
        /// <returns>The current stat value for this turn.</returns>
        public int GetValue(bool previewValue = false)
        {
            if (previewValue)
                return preview;
            else
                return current;
        }

        /// <summary>
        /// Increment the stat value. This function is not intended to be called directly.
        /// 
        /// This function is automatically called when the TrackedValue is registered by calling SetTrackedValueHandler
        /// after retrieving the TrackedValue from the framework. Instead you should call CardStatistics.IncrementStat
        /// with your TrackedValueType.
        /// </summary>
        public override void IncrementValue(CardState? card, int amount, CardStatistics.EntryDuration entryDuration = CardStatistics.EntryDuration.ThisTurn)
        {
            if (entryDuration != CardStatistics.EntryDuration.ThisTurn) 
                return;

            int previous = ActiveStat;
            if (SaveManager != null && SaveManager.PreviewMode)
            {
                preview = Math.Clamp(preview + amount, 0, GetMaximum());
            }
            else
            {
                int oldCurrent = current;
                current = Math.Clamp(current + amount, 0, GetMaximum());
                preview = current;
                if (current != oldCurrent)
                    ValueChanged(current, previous, card, entryDuration);
            }
        }

        /// <summary>
        /// Helper function to directly modify the stat. For testing.
        /// </summary>
        /// <param name="amount">Set the current value for EntryDuration.</param>
        /// <param name="entryDuration">EntryDuration to modify.</param>
        public void SetValue(CardState? card, int amount, CardStatistics.EntryDuration entryDuration = CardStatistics.EntryDuration.ThisTurn, bool notify = true)
        {
            if (entryDuration != CardStatistics.EntryDuration.ThisTurn)
                return;
            int previous = ActiveStat;
            if (SaveManager != null && SaveManager.PreviewMode)
            {
                preview = Math.Clamp(amount, 0, GetMaximum());
            }
            else
            {
                int oldCurrent = current;
                current = Math.Clamp(amount, 0, GetMaximum());
                preview = current;
                if (current != oldCurrent)
                    ValueChanged(current, previous, card, entryDuration);
            }
        }

        public virtual int GetMaximum()
        {
            return maximum;
        }

        public override void OnBattleEnd()
        {
        }

        public override void Reset()
        {
            current = 0;
            preview = 0;
            ValueChanged(current);
        }

        public override void UpdateStatsForNextTurn()
        {
        }

        public override void OnCombatPreviewEnabled()
        {
            preview = current;
        }

        public override void OnCombatPreviewDisabled()
        {
            preview = current;
        }

        public virtual string Serialize()
        {
            return current.ToString();
        }

        public virtual void Deserialize(string data)
        {
            current = 0;
            Int32.TryParse(data, out current);
            ValueChanged(current);
        }

        public virtual bool ShouldSerialize()
        {
            if (associatedClass == null)
                return true;

            if (SaveManager!.GetMainClass() != associatedClass && SaveManager.GetSubClass() != associatedClass)
                return false;

            return true;
        }
    }
}
