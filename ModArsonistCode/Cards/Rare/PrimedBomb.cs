using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ModArsonist.ModArsonistCode.Cards;
using ModArsonist.ModArsonistCode.Commands;

namespace ModArsonist.ModArsonistCode.Cards.Rare;

public class PrimedBomb() : ModArsonistCard(3,
    CardType.Attack, CardRarity.Rare,
    TargetType.AllEnemies), IBeforeIgnite
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(18, ValueProp.Move)
    ];
    
    protected override HashSet<CardTag> CanonicalTags
    {
        get => new HashSet<CardTag>() { ArsonistKeywords.Bomb };
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, play)
            .TargetingAllOpponents(CombatState!)
            .WithHitFx("vfx/vfx_attack_blunt")
            .Execute(choiceContext);
    }
    
    public async Task BeforeIgnite(PlayerChoiceContext choiceContext, Player player)
    {
        if (this.Owner != player || this.Pile.Type == PileType.Discard || this.Pile.Type == PileType.Exhaust)
            return;
        await CardCmd.AutoPlay(choiceContext, this, (Creature)null);
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(6);
    }
}