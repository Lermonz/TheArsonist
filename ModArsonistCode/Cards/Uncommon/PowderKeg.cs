using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ModArsonist.ModArsonistCode.Cards;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Cards.Uncommon;

public class PowderKeg() : ModArsonistCard(1,
    CardType.Power, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<PowderKegPower>(50),
        new PowerVar<DousePower>(6)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<IgnitePower>(),
        HoverTipFactory.FromPower<DousePower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        (await PowerCmd.Apply<PowderKegPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars[nameof(PowderKegPower)].BaseValue,
            Owner.Creature,
            this))?.IncrementDouseRemove();
        
    }

    protected override void OnUpgrade()
    {
        DynamicVars[nameof(PowderKegPower)].UpgradeValueBy(25);
    }
}