using System;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Powers;

public class EndlessRantPower() : ModArsonistPower
{
    public bool _isAlreadyApplying;
    
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if (amount == 0 || power.GetTypeForAmount(amount) != PowerType.Debuff || !power.Owner.IsEnemy ||
            power is ITemporaryPower || applier != Owner || _isAlreadyApplying || power is EndlessRantStrengthDownPower)
        {
            if (power is EndlessRantStrengthDownPower)
            {
                return;
            }
            _isAlreadyApplying = false;
            return;
        }
        Flash();
        _isAlreadyApplying = true;
        await PowerCmd.Apply<EndlessRantStrengthDownPower>(choiceContext, power.Owner, Amount, Owner, null);
    }
    
    
}