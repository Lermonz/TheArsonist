using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ModArsonist.ModArsonistCode.Cards;
using ModArsonist.ModArsonistCode.Commands;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Cards.Rare;

public class Engulf() : ModArsonistCard(2,
    CardType.Skill, CardRarity.Rare,
    TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<DousePower>(6)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<DousePower>(),
        HoverTipFactory.FromPower<IgnitePower>()
    ];
    
    // public override IEnumerable<CardKeyword> CanonicalKeywords =>
    // [
    //     CardKeyword.Exhaust
    // ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<DousePower>(
            choiceContext,
            this.CombatState?.HittableEnemies,
            DynamicVars[nameof(DousePower)].BaseValue,
            Owner.Creature,
            this);
        await ArsonistCmd.Ignite(choiceContext, this.Owner);
        await Cmd.CustomScaledWait(0.1f, 0.25f);
        await ArsonistCmd.Ignite(choiceContext, this.Owner);
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars[nameof(DousePower)].UpgradeValueBy(4);
    }
}