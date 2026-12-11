using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using ModArsonist.ModArsonistCode.Cards;

namespace ModArsonist.ModArsonistCode.Cards.Rare;

public class Reorganize() : ModArsonistCard(1,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CardPileCmd.Draw(choiceContext, this.DynamicVars.Cards.BaseValue, this.Owner);
        CardSelectorPrefs prefs = new CardSelectorPrefs(this.SelectionScreenPrompt, this.DynamicVars.Cards.IntValue);
        await CardPileCmd.Add(await CardSelectCmd.FromHand(choiceContext, this.Owner, prefs, null, (AbstractModel) this), PileType.Draw, CardPilePosition.Random);
        await CardPileCmd.AutoPlayFromDrawPile(choiceContext, this.Owner, this.DynamicVars.Cards.IntValue, CardPilePosition.Top, false);
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars.Cards.UpgradeValueBy(1);
    }
}