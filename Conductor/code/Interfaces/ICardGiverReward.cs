using System;
using System.Collections.Generic;
using System.Text;

namespace Conductor.Interfaces
{

    [Obsolete("Use IRewardWithCards instead. This interface no longer functions and will be completely removed on 12/31/2026.")]
    public interface ICardGiverReward
    {
        List<CardData> GetAllCardData();
    }

    public interface IRewardWithCards
    {
        List<CardData> GetAllCardData();
    }
}
