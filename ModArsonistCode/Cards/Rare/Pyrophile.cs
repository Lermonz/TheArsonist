using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ModArsonist.ModArsonistCode.Cards;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Cards.Rare;

public class Pyrophile() : ModArsonistCard(1,
    CardType.Skill, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<FlamingPower>(1),
        new EnergyVar(1),
        new PowerVar<PyrophilePower>(1)
    ];
    
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<FlamingPower>(
            choiceContext,
            play.Target!,
            DynamicVars.Energy.BaseValue,
            Owner.Creature,
            this);
        int energyAmount = play.Target != null ? play.Target.GetPowerAmount<FlamingPower>() : 0;
        await PlayerCmd.GainEnergy(energyAmount, Owner);
        await PowerCmd.Apply<PyrophilePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars[nameof(PyrophilePower)].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}