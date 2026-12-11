using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Powers;

public class SprayNozzlePower() : ModArsonistPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<DousePower>()
    ];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
            return;
        Flash();
        await Cmd.CustomScaledWait(0.15f, 0.3f);
        await PowerCmd.Apply<DousePower>(
            new ThrowingPlayerChoiceContext(),
            CombatState.HittableEnemies,
            Amount,
            Owner,
            null);
    }
    
}