using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Powers;

public class ChainReactionPower() : ModArsonistPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if (power is FlamingPower && amount > 0)
        {
            Flash();
            for (int i = 0; i < Amount; i++)
            {
                foreach (Creature hittableEnemy in CombatState.HittableEnemies)
                {
                    FlamingPower burnPower = hittableEnemy.GetPower<FlamingPower>();
                    if (burnPower != null)
                        await burnPower.Trigger();
                }
            }
        }
    }
}