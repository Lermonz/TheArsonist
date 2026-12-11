using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using ModArsonist.ModArsonistCode.Relics;

namespace ModArsonist.ModArsonistCode.Relics;

public class RustyWrench() : ModArsonistRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Rare;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(2)
    ];
    
    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner.Creature) || Owner.PlayerCombatState.TurnNumber > 1)
            return;
        IReadOnlyList<CardModel> list1 = Owner.Character.CardPool.GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint).Where((Func<CardModel, bool>) (c => c.Tags.Contains(ArsonistKeywords.Bomb))).ToList();
        if (list1.Count <= 0)
            return;
        List<CardModel> list2 = CardFactory.GetDistinctForCombat(Owner, list1, DynamicVars.Cards.IntValue, Owner.RunState.Rng.CombatCardGeneration).ToList();
        Flash();
        IReadOnlyList<CardPileAddResult> combat = await CardPileCmd.AddGeneratedCardsToCombat(list2, PileType.Hand, Owner);
    }

    
}