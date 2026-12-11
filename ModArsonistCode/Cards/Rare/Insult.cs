using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using ModArsonist.ModArsonistCode.Cards;
using ModArsonist.ModArsonistCode.Commands;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Cards.Rare;

public class Insult() : ModArsonistCard(0,
    CardType.Skill, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<FlamingPower>(6),
        new PowerVar<DousePower>(2)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<FlamingPower>(),
        HoverTipFactory.FromPower<DousePower>(),
        HoverTipFactory.FromKeyword(ArsonistKeywords.Ferment)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<FlamingPower>(
            choiceContext,
            play.Target!,
            DynamicVars[nameof(FlamingPower)].BaseValue,
            Owner.Creature,
            this);
        await PowerCmd.Apply<DousePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars[nameof(DousePower)].BaseValue,
            Owner.Creature,
            this);
        CardModel card = (await CardSelectCmd.FromHand(choiceContext, this.Owner, new CardSelectorPrefs(this.SelectionScreenPrompt, 1), (Func<CardModel, bool>) (c => !c.GetKeywordsWithSources(KeywordSources.Local).Contains(ArsonistKeywords.Ferment)), (AbstractModel) this)).FirstOrDefault<CardModel>();
        if (card == null)
            return;
        //CardCmd.ApplyKeyword(card, ArsonistKeywords.Ferment);
        await ArsonistCmd.Ferment(choiceContext, card, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars[nameof(FlamingPower)].UpgradeValueBy(3);
    }
}