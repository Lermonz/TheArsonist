using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ModArsonist.ModArsonistCode.Cards;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Cards.Rare;

public class Malpractice() : ModArsonistCard(2,
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<MalpracticePower>(50)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "PowerUp", Owner.Character.PowerUpAnimDelay);
        (await PowerCmd.Apply<MalpracticePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars[nameof(MalpracticePower)].BaseValue,
            Owner.Creature,
            this))?.IncrementDouse();
    }

    protected override void OnUpgrade()
    {
        DynamicVars[nameof(MalpracticePower)].UpgradeValueBy(25);
    }
}