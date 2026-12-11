using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Powers;

public class PartyTrickPower() : ModArsonistPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (!card.Keywords.Contains(ArsonistKeywords.Ferment) || card.Owner != Owner.Player)
            return;
        await DealDamageToRandomEnemy();
    }

    public async Task DealDamageToRandomEnemy()
    {
        IReadOnlyList<Creature> hittableEnemies = CombatState.HittableEnemies;
        if (hittableEnemies.Count == 0)
            return;
        //Creature target = Owner.Player.RunState.Rng.CombatTargets.NextItem(hittableEnemies);
        Flash();
        await Cmd.CustomScaledWait(0.1f, 0.2f);
        IEnumerable<DamageResult> damageResults = await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), hittableEnemies, Amount, ValueProp.Unpowered, Owner);
    }
}