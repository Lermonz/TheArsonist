using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using ModArsonist.ModArsonistCode.Cards;
using ModArsonist.ModArsonistCode.Powers;
using ModArsonist.ModArsonistCode.Relics;

namespace ModArsonist.ModArsonistCode.Relics;

public class EternalFlame() : ModArsonistRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Ancient;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<DousePower>("StartOfCombat", 12),
        new PowerVar<DousePower>("StartOfTurn", 2)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<DousePower>()
    ];

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        foreach (Creature hittableEnemy in Owner.Creature.CombatState.HittableEnemies)
        {
            if (!participants.Contains(Owner.Creature)) return;
            if (!(Owner.PlayerCombatState.TurnNumber > 1))
            {
                await PowerCmd.Apply<DousePower>(
                    choiceContext,
                    hittableEnemy,
                    DynamicVars["StartOfCombat"].BaseValue,
                    Owner.Creature,
                    null);
            }
            await PowerCmd.Apply<DousePower>(
                choiceContext,
                hittableEnemy,
                DynamicVars["StartOfTurn"].BaseValue,
                Owner.Creature,
                null);
        }
    }

    
}