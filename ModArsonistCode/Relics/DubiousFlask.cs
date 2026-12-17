using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
            return !IsActivating
                ? DouseApplied % DynamicVars.Cards.IntValue
                : DynamicVars.Cards.IntValue;
        }
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(3),
        new DynamicVar("CardDraw", 1)
    ];
    
    public bool _isActivating;
    public int _douseApplied;
    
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

    public int DouseApplied
    {
        get => _douseApplied;
        set
        {
            AssertMutable();
            _douseApplied = value;
            UpdateDisplay();
        }
    }

    public void UpdateDisplay()
    {
        if (IsActivating || !CombatManager.Instance.IsInProgress)
        {
            Status = RelicStatus.Normal;
        }
        else
        {
            int intValue = DynamicVars.Cards.IntValue;
            Status = DouseApplied % intValue == intValue - 1 ? RelicStatus.Active : RelicStatus.Normal;
        }
        InvokeDisplayAmountChanged();
    }

    // public override Task BeforeSideTurnStart(
    //     PlayerChoiceContext choiceContext,
    //     CombatSide side,
    //     IReadOnlyList<Creature> participants,
    //     ICombatState combatState)
    // {
    //     if (!participants.Contains(Owner.Creature))
    //         return Task.CompletedTask;
    //     DouseApplied = 0;
    //     Status = RelicStatus.Normal;
    //     return Task.CompletedTask;
    // }
    
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power is not DousePower || amount == 0 || applier != Owner.Creature || !CombatManager.Instance.IsInProgress)
            return;
        DouseApplied++;
        if (DouseApplied % DynamicVars.Cards.IntValue != 0)
            return;
        TaskHelper.RunSafely(DoActivateVisuals());
        await CardPileCmd.Draw(choiceContext, DynamicVars["CardDraw"].BaseValue, Owner);
        DouseApplied -= DynamicVars.Cards.IntValue;
    }

    public async Task DoActivateVisuals()
    {
        IsActivating = true;
        Flash();
        await Cmd.Wait(1f);
        IsActivating = false;
    }
}