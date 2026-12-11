using System.Collections.Generic;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace ModArsonist.ModArsonistCode.Commands;

public class ArsonistHistory : CombatHistory
{
    public void CardFermented(ICombatState combatState, CardModel card)
    {
        this.Add(combatState, (CombatHistoryEntry) new CardFermentedEntry(card, combatState.RoundNumber, combatState.CurrentSide, this, (IEnumerable<Player>) combatState.Players));
    }
}