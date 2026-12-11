using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using ModArsonist.ModArsonistCode.Powers;
using ModArsonist.ModArsonistCode.Relics;

namespace ModArsonist.ModArsonistCode.Relics;

public class DubiousFlask() : ModArsonistRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Rare;
    
    public override bool ShowCounter => CombatManager.Instance.IsInProgress;

    public override int DisplayAmount {
        get
        {
            return !this.IsActivating
                ? this.DouseAppliedThisTurn % this.DynamicVars.Cards.IntValue
                : this.DynamicVars.Cards.IntValue;
        }
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(3),
        new DynamicVar("CardDraw", 1)
    ];
    
    public bool _isActivating;
    public int _douseAppliedThisTurn;
    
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

    public int DouseAppliedThisTurn
    {
        get => this._douseAppliedThisTurn;
        set
        {
            this.AssertMutable();
            this._douseAppliedThisTurn = value;
            this.UpdateDisplay();
        }
    }

    public void UpdateDisplay()
    {
        if (this.IsActivating || !CombatManager.Instance.IsInProgress)
        {
            this.Status = RelicStatus.Normal;
        }
        else
        {
            int intValue = this.DynamicVars.Cards.IntValue;
            this.Status = this.DouseAppliedThisTurn % intValue == intValue - 1 ? RelicStatus.Active : RelicStatus.Normal;
        }
        this.InvokeDisplayAmountChanged();
    }

    public override Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains<Creature>(this.Owner.Creature))
            return Task.CompletedTask;
        this.DouseAppliedThisTurn = 0;
        this.Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }
    
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power is not DousePower || amount == 0 || applier != this.Owner.Creature || !CombatManager.Instance.IsInProgress)
            return;
        this.DouseAppliedThisTurn++;
        if (this.DouseAppliedThisTurn % this.DynamicVars.Cards.IntValue != 0)
            return;
        TaskHelper.RunSafely(this.DoActivateVisuals());
        await CardPileCmd.Draw(choiceContext,
            this.DynamicVars["CardDraw"].BaseValue,
            this.Owner);
    }

    public async Task DoActivateVisuals()
    {
        this.IsActivating = true;
        this.Flash();
        await Cmd.Wait(1f);
        this.IsActivating = false;
    }

    public override Task AfterCombatEnd(CombatRoom _)
    {
        this.IsActivating = false;
        return Task.CompletedTask;
    }
}