using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ModArsonist.ModArsonistCode.Powers;
using ModArsonist.ModArsonistCode.Relics;

namespace ModArsonist.ModArsonistCode.Relics;

public class Sparkler() : ModArsonistRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Common;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<FlamingPower>(3)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<FlamingPower>()
    ];
    
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner)
            return;
        ICombatState combatState = player.Creature.CombatState;
        if (Owner.PlayerCombatState.TurnNumber != 1)
            return;
        Flash();
        Creature enemy = Owner.RunState.Rng.CombatTargets.NextItem(combatState.HittableEnemies);
        await PowerCmd.Apply<FlamingPower>(
            choiceContext,
            enemy,
            DynamicVars[nameof(FlamingPower)].BaseValue,
            Owner.Creature,
            null);
    }
}