namespace Conductor.StatusEffects
{
    public sealed class StatusEffectGrowthState : StatusEffectState
    {
        private int MaxHPBuffValue(int stacks)
        {
            return GetMagnitudePerStack() * stacks;
        }

        public override void OnStacksAdded(CharacterState character, int numStacksAdded, CharacterState.AddStatusEffectParams addStatusEffectParams, ICoreGameManagers coreGameManagers)
        {
            if (character == null)
            {
                Plugin.Logger.LogError("StatusEffectGrowthState.OnStackAdded() could not add buff because a NULL character was provided.");
            }
            else if (numStacksAdded > 0)
            {
                character.BuffMaxHPNoHeal(MaxHPBuffValue(numStacksAdded));
            }
        }

        public override void OnStacksRemoved(CharacterState character, int numStacksRemoved, ICoreGameManagers coreGameManagers)
        {
            if (character == null)
            {
                Plugin.Logger.LogError("StatusEffectGrowthState.OnStackRemoved() could not remove buff because a NULL character was provided.");
            }
            else if (numStacksRemoved > 0)
            {
                character.DebuffMaxHPNoSacrifice(MaxHPBuffValue(numStacksRemoved), 1, decreaseHp: false);
            }
        }

        public override int GetEffectMagnitude(int stacks = 1)
        {
            return MaxHPBuffValue(stacks);
        }

        public override int GetMagnitudePerStack()
        {
            return GetParamInt() + relicManager.GetModifiedStatusMagnitudePerStack("growth", GetAssociatedCharacter().GetTeamType());
        }
    }
}
