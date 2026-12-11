using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using ModArsonist.ModArsonistCode.Cards;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Cards.Rare;

public class FireCrackerBomb() : ModArsonistCard(1,
    CardType.Attack, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(13, ValueProp.Move),
        new DynamicVar("Turns", 2),
        new DynamicVar("BombDamage", 13),
        new CardsVar(2)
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
            .Targeting(play.Target)
            .WithHitFx("vfx/vfx_attack_blunt")
            .Execute(choiceContext);
        (await PowerCmd.Apply<FireCrackerPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["Turns"].BaseValue,
            Owner.Creature,
            this))!.SetDamage(DynamicVars["BombDamage"].BaseValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
        DynamicVars["BombDamage"].UpgradeValueBy(3);
    }
}