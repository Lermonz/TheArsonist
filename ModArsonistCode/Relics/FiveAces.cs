using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using ModArsonist.ModArsonistCode.Relics;

namespace ModArsonist.ModArsonistCode.Relics;

public class FiveAces() : ModArsonistRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Shop;

    public override bool ShowCounter => true;
    
    public override int DisplayAmount
    {
        get => !IsActivating ? DrawPilePlayed : DynamicVars.Cards.IntValue;
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(5)
    ];
    
    public bool _isActivating;
    public int _drawPilePlayed;
    
    public bool IsActivating
    {
        get => _isActivating;
        set
        {
            AssertMutable();
            _isActivating = value;
            UpdateDisplay();
        }
    }

    [SavedProperty]
    public int DrawPilePlayed
    {
        get => _drawPilePlayed;
        set
        {
            AssertMutable();
            if (_drawPilePlayed == value)
                return;
            _drawPilePlayed = value;
            UpdateDisplay();
        }
    }
    
    public int DrawPileThreshold => DynamicVars.Cards.IntValue;

    public void UpdateDisplay()
    {
        if (IsActivating)
            Status = RelicStatus.Normal;
        else
            Status = DrawPilePlayed == DrawPileThreshold - 1 ? RelicStatus.Active : RelicStatus.Normal;
        InvokeDisplayAmountChanged();
    }

    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card.Owner != Owner || oldPileType != PileType.Draw || card.Pile.Type != PileType.Play)
            return;
        DrawPilePlayed++;
        if (DrawPilePlayed < DrawPileThreshold)
            return;
        TaskHelper.RunSafely(DoActivateVisuals());
        Rng combatCardSelection = Owner.RunState.Rng.CombatCardSelection;
        IReadOnlyList<CardModel> cards = PileType.Hand.GetPile(Owner).Cards;
        List<CardModel> list = cards.Where((Func<CardModel, bool>) (c => c.EnergyCost.GetWithModifiers(CostModifiers.None) > 0 || c.BaseStarCost > 0)).ToList();
        (((combatCardSelection.NextItem(list.Where((Func<CardModel, bool>) (c => c.CostsEnergyOrStars(true)))) ?? combatCardSelection.NextItem(cards.Where((Func<CardModel, bool>) (c => c.CostsEnergyOrStars(true))))) ?? combatCardSelection.NextItem(list)) ?? combatCardSelection.NextItem(cards))?.SetToFreeThisTurn();
        DrawPilePlayed -= DrawPileThreshold;
    }

    public async Task DoActivateVisuals()
    {
        IsActivating = true;
        Flash();
        await Cmd.Wait(1f);
        IsActivating = false;
    }
}