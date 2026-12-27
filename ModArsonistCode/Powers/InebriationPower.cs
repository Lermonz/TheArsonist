using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using ModArsonist.ModArsonistCode.Commands;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Powers;

public class InebriationPower() : ModArsonistPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<DousePower>()
    ];

    // public async Task AfterFerment(PlayerChoiceContext choiceContext, CardModel card, Player player)
    // {
    //     if (player != Owner.Player)
    //         return;
    //     Flash();
    //     Creature target = Owner.Player.RunState.Rng.CombatTargets.NextItem(CombatState.HittableEnemies);
    //     if (target == null)
    //         return;
    //     await PowerCmd.Apply<DousePower>(new ThrowingPlayerChoiceContext(), target, Amount, Owner, null);
    // }
    
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if (amount == 0 || power.GetTypeForAmount(amount) != PowerType.Debuff || power.Owner != Owner ||
            power is ITemporaryPower || CombatState.CurrentSide != Owner.Side)
            return;
        Flash();
        Creature target = Owner.Player.RunState.Rng.CombatTargets.NextItem(CombatState.HittableEnemies);
        if (target == null)
            return;
        await PowerCmd.Apply<DousePower>(new ThrowingPlayerChoiceContext(), target, Amount, Owner, null);
    }
}