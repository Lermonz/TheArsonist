using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Powers;

public class StaggerPower() : ModArsonistPower
{
    public override PowerType Type =>
        PowerType.Debuff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public bool _isAlreadyApplying;
    public bool _applyOnlyOnce;

    private PowerModel? _powerModel;
    
    // public List<PowerModel>? _doubledPowers;

    // public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    // {
    //     _isApplyingSelf = true;
    //     return Task.CompletedTask;
    // }

    public override async Task BeforePowerAmountChanged(PowerModel power, decimal amount, Creature target, Creature? applier,
        CardModel? cardSource)
    {
        if (power is StaggerPower && amount < 0)
        {
            _isAlreadyApplying = false;
            return;
        }
        if (amount != 0 && power.GetTypeForAmount(amount) == PowerType.Debuff && target == Owner)
            _powerModel = power;
    }

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if (_powerModel == null || Owner != power.Owner || _isAlreadyApplying || (power is StaggerPower && amount < 0))
            return;
        _isAlreadyApplying = true;
        await Cmd.Wait(0.1f);
        await PowerCmd.Apply(choiceContext, power, Owner, amount, applier, null);
        await PowerCmd.Decrement(this);
    }

    // public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
    //     CardModel? cardSource)
    // {
    //     if(_isFinishedTriggering)
    //         PowerCmd.Decrement(this);
    //     return Task.CompletedTask;
    // }

    // public override decimal ModifyPowerAmountGivenMultiplicative(PowerModel power, Creature giver, decimal amount, Creature? target,
    //     CardModel? cardSource)
    // {
    //     if (amount <= 0 || power.GetTypeForAmount(amount) != PowerType.Debuff || power.Owner != this.Owner || _isFinishedTriggering)
    //         return 1;
    //     else
    //     {
    //         _isFinishedTriggering = true;
    //         return 2;
    //     }
    // }
    
    // public List<PowerModel> DoubledPowers
    // {
    //     get
    //     {
    //         this.AssertMutable();
    //         if (this._doubledPowers == null)
    //             this._doubledPowers = new List<PowerModel>();
    //         return this._doubledPowers;
    //     }
    // }
    
    // public bool HasDoubledTemporaryPowerSource(PowerModel power)
    // {
    //     return this.DoubledPowers.OfType<ITemporaryPower>().Any<ITemporaryPower>((Func<ITemporaryPower, bool>) (p => p.InternallyAppliedPower.GetType() == power.GetType()));
    // }
}