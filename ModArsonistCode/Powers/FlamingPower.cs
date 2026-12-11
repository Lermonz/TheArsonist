using MegaCrit.Sts2.Core.Combat;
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

public class FlamingPower() : ModArsonistPower
{
    public override PowerType Type =>
        PowerType.Debuff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(5, ValueProp.Unblockable)
    ];

    public int TriggerDamage
    {
        get
        {
            return 5 + this.Owner.CombatState.GetOpponentsOf(this.Owner)
                .Where<Creature>((Func<Creature, bool>)(c => c.IsAlive))
                .Sum<Creature>((Func<Creature, int>)(a => a.GetPowerAmount<TorrefyPower>()));
        }
    }
    
    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains<Creature>(this.Owner))
            return;
        await this.Trigger();
    }

    public async Task Trigger()
    {
        IEnumerable<DamageResult> damageResults = await CreatureCmd.Damage((PlayerChoiceContext) new ThrowingPlayerChoiceContext(), this.Owner, (Decimal) this.TriggerDamage, ValueProp.Unblockable | ValueProp.Unpowered, (CardModel) null, (CardPlay) null);
        if (this.Owner.IsAlive)
            await PowerCmd.Decrement((PowerModel) this);
    }

    
}