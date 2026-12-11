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
        get => !this.IsActivating ? this.DrawPilePlayed : this.DynamicVars.Cards.IntValue;
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(5)
    ];
    
    public bool _isActivating;
    public int _drawPilePlayed;
    
    public bool IsActivating
    {
        get => this._isActivating;
        set
        {
            this.AssertMutable();
            this._isActivating = value;
            this.UpdateDisplay();
        }
    }

    [SavedProperty]
    public int DrawPilePlayed
    {
        get => this._drawPilePlayed;
        set
        {
            this.AssertMutable();
            if (this._drawPilePlayed == value)
                return;
            this._drawPilePlayed = value;
            this.UpdateDisplay();
        }
    }
    
    public int DrawPileThreshold => this.DynamicVars.Cards.IntValue;

    public void UpdateDisplay()
    {
        if (this.IsActivating)
            this.Status = RelicStatus.Normal;
        else
            this.Status = this.DrawPilePlayed == this.DrawPileThreshold - 1 ? RelicStatus.Active : RelicStatus.Normal;
        this.InvokeDisplayAmountChanged();
    }

    public void NotifySkillPlayed() => ++this.DrawPilePlayed;

    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card.Owner != this.Owner || oldPileType != PileType.Draw || card.Pile.Type != PileType.Play)
            return;
        this.DrawPilePlayed++;
        if (this.DrawPilePlayed < this.DrawPileThreshold)
            return;
        TaskHelper.RunSafely(this.DoActivateVisuals());
        Rng combatCardSelection = this.Owner.RunState.Rng.CombatCardSelection;
        IReadOnlyList<CardModel> cards = PileType.Hand.GetPile(this.Owner).Cards;
        List<CardModel> list = cards.Where<CardModel>((Func<CardModel, bool>) (c => c.EnergyCost.GetWithModifiers(CostModifiers.None) > 0 || c.BaseStarCost > 0)).ToList<CardModel>();
        (((combatCardSelection.NextItem<CardModel>(list.Where<CardModel>((Func<CardModel, bool>) (c => c.CostsEnergyOrStars(true)))) ?? combatCardSelection.NextItem<CardModel>(cards.Where<CardModel>((Func<CardModel, bool>) (c => c.CostsEnergyOrStars(true))))) ?? combatCardSelection.NextItem<CardModel>((IEnumerable<CardModel>) list)) ?? combatCardSelection.NextItem<CardModel>((IEnumerable<CardModel>) cards))?.SetToFreeThisTurn();
        this.DrawPilePlayed -= this.DrawPileThreshold;
    }

    public async Task DoActivateVisuals()
    {
        this.IsActivating = true;
        this.Flash();
        await Cmd.Wait(1f);
        this.IsActivating = false;
    }
}