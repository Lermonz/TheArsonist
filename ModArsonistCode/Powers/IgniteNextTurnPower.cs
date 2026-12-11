using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using ModArsonist.ModArsonistCode.Commands;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Powers;

public class IgniteNextTurnPower() : ModArsonistPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner))
            return;
        Flash();
        await Cmd.CustomScaledWait(0.15f, 0.25f);
        await ArsonistCmd.Ignite(new ThrowingPlayerChoiceContext(), Owner.Player);
        await PowerCmd.Remove(this);
    }
    
}