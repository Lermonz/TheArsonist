using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
        new DamageVar(6, ValueProp.Unblockable)
    ];

    public int TriggerDamage
    {
        get
        {
            return DynamicVars.Damage.IntValue + Owner.CombatState.GetOpponentsOf(Owner)
                .Where((Func<Creature, bool>)(c => c.IsAlive))
                .Sum((Func<Creature, int>)(a => a.GetPowerAmount<TorrefyPower>()));
        }
    }
    
    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner))
            return;
        await Trigger();
    }

    public async Task Trigger()
    {
        await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), Owner, TriggerDamage, ValueProp.Unblockable | ValueProp.Unpowered, null, null);
        if (Owner.IsAlive)
            await PowerCmd.Decrement(this);
    }

    
}