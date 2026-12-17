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

public class HeadlessCoin() : ModArsonistRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Shop;

    public override bool ShowCounter => true;
    
    public override int DisplayAmount
    {
        get => !IsActivating ? PlayedFromHand : DynamicVars["CardThreshold"].IntValue;
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar("CardThreshold", 10),
        new CardsVar("FromDraw", 1)
    ];
    
    public bool _isActivating;
    public int _playedFromHand;
    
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
    public int PlayedFromHand
    {
        get => _playedFromHand;
        set
        {
            AssertMutable();
            if (_playedFromHand == value)
                return;
            _playedFromHand = value;
            UpdateDisplay();
        }
    }
    
    public int PlayThreshold => DynamicVars["CardThreshold"].IntValue;

    public void UpdateDisplay()
    {
        if (IsActivating)
            Status = RelicStatus.Normal;
        else
            Status = PlayedFromHand == PlayThreshold - 1 ? RelicStatus.Active : RelicStatus.Normal;
        InvokeDisplayAmountChanged();
    }

    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card.Owner != Owner || oldPileType != PileType.Hand || card.Pile.Type != PileType.Play)
            return;
        PlayedFromHand++;
    }

    public override async Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (PlayedFromHand < PlayThreshold)
            return;
        PlayedFromHand -= PlayThreshold;
        TaskHelper.RunSafely(DoActivateVisuals());
        await CardPileCmd.AutoPlayFromDrawPile(choiceContext, Owner, DynamicVars["FromDraw"].IntValue, CardPilePosition.Top, false);
    }
    
    public async Task DoActivateVisuals()
    {
        IsActivating = true;
        Flash();
        await Cmd.Wait(1f);
        IsActivating = false;
    }
}