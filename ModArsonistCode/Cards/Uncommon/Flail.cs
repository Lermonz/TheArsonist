using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

using ModArsonist.ModArsonistCode.Cards;
using ModArsonist.ModArsonistCode.Commands;

namespace ModArsonist.ModArsonistCode.Cards.Uncommon;

public sealed class Flail() : ModArsonistCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.RandomEnemy){
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(10, ValueProp.Move),
        new HitCountVar(2),
        new PowerVar<StrengthPower>(-1)
    ];
    
    //protected override bool ShouldGlowGoldInternal => DynamicVars.HitCount.BaseValue > 1;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<StrengthPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(DynamicVars.HitCount.IntValue)
            .FromCard(this, play).TargetingRandomOpponents(CombatState).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, DynamicVars["StrengthPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
    }
    
    // public async Task AfterFerment(PlayerChoiceContext choiceContext, CardModel card, Player player)
    // {
    //     if (player != Owner)
    //         return;
    //     DynamicVars.HitCount.BaseValue = 2;
    // }
    //
    // public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    // {
    //     DynamicVars.HitCount.BaseValue = 1;
    // }
}