using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Powers;

public class MalpracticePower() : ModArsonistPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<DousePower>(0)
    ];

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        if (!props.IsPoweredAttack() || cardSource == null || cardSource.Owner.Creature != this.Owner)
            return 1;
        return 1 + (Decimal) this.Amount / 100;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Player.Creature != this.Owner || cardPlay.Card.Type != CardType.Attack)
            return;
        await PowerCmd.Apply<DousePower>(
            choiceContext,
            this.Owner,
            DynamicVars[nameof(DousePower)].BaseValue,
            this.Owner,
            null);
    }
    
    public void IncrementDouse()
    {
        this.AssertMutable();
        ++this.DynamicVars[nameof(DousePower)].BaseValue;
    }
}