using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ModArsonist.ModArsonistCode.Cards;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Cards.Rare;

public class AutoFuse() : ModArsonistCard(1,
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<AutoFusePower>(15)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        (await PowerCmd.Apply<AutoFusePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars[nameof(AutoFusePower)].BaseValue,
            Owner.Creature,
            this))!.SetCardTimer(DynamicVars[nameof(AutoFusePower)].BaseValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars[nameof(AutoFusePower)].UpgradeValueBy(-5);
    }
}