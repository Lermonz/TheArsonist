using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ModArsonist.ModArsonistCode.Cards;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Cards.Rare;

public class Alcoholism() : ModArsonistCard(1,
    CardType.Power, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<AlcoholismPower>(1)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromKeyword(ArsonistKeywords.Ferment)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        (await PowerCmd.Apply<AlcoholismPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars[nameof(AlcoholismPower)].BaseValue,
            Owner.Creature,
            this))?.IncrementFerment();
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}