using System.Collections.Generic;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace ModArsonist.ModArsonistCode.Commands;

public class CardFermentedEntry : CombatHistoryEntry
{
    public CardModel Card { get; }

    public override string Description
    {
        get => $"{Actor.Player.Character.Id.Entry} fermented {Card.Id.Entry}";
    }
    
    public CardFermentedEntry(
        CardModel card,
        int roundNumber,
        CombatSide currentSide,
        CombatHistory history,
        IEnumerable<Player> players)
        : base(card.Owner.Creature, roundNumber, currentSide, history, players)
    {
        Card = card;
    }
}