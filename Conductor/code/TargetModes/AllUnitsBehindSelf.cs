using static TargetHelper;

namespace Conductor.TargetModes
{
    /// <summary>
    /// Target mode that targets all units behind self. Only meaningful when played from an effect in a CharacterTrigger.
    /// </summary>
    class AllUnitsBehindSelf : CharacterTargetSelector
    {
        public override CardTargetMode CardTargetMode { get; } = CardTargetMode.Targetless;
        public override bool ResolvesToSingleTarget => false;

        public override void FilterTargets(CollectTargetsData data, ICoreGameManagers coreGameManagers, IReadOnlyList<CharacterState> allValidTargets, List<CharacterState> chosenTargets)
        {
            CharacterState? selfTarget = data.selfTarget;

            if (selfTarget == null)
            {
                Plugin.Logger.LogWarning($"{GetType().Name} is not used for an effect within a CharacterTrigger. There is no selfTarget for this TargetMode to work.");
                return;
            }

            if (selfTarget.GetSpawnPoint() == null || selfTarget.GetCurrentRoomIndex() != data.roomIndex)
            {
                return;
            }

            int indexInRoom = selfTarget.GetSpawnPoint().GetIndexInRoom();
            for (int m = 0; m < allValidTargets.Count; m++)
            {
                CharacterState character = allValidTargets[m];
                if (!(character == selfTarget) && character.GetSpawnPoint() != null && character.GetSpawnPoint().GetIndexInRoom() > indexInRoom)
                {
                    chosenTargets.Add(character);
                }
            }
        }
    }
}
