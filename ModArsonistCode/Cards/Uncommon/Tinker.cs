using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using ModArsonist.ModArsonistCode.Cards;
using ModArsonist.ModArsonistCode.Character;

namespace ModArsonist.ModArsonistCode.Cards.Uncommon;

public class Tinker() : ModArsonistCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(9, ValueProp.Move),
        new CardsVar(2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(this.Owner.Creature, "Cast", this.Owner.Character.CastAnimDelay);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        // IEnumerable<CardModel> list = (IEnumerable<CardModel>) PileType.Exhaust.GetPile(this.Owner).Cards
        //     .Where<CardModel>((Func<CardModel, bool>) (c => c.Tags.Contains<CardTag>(CardTag.Shiv))).ToList<CardModel>();
        IEnumerable<CardModel> list = (IEnumerable<CardModel>)CardFactory.GetDistinctForCombat(this.Owner,
            ModelDb.CardPool<ModArsonistCardPool>().GetUnlockedCards(this.Owner.UnlockState, this.RunState.CardMultiplayerConstraint)
                .Where<CardModel>((Func<CardModel, bool>) (c => c.Tags.Contains<CardTag>(ArsonistKeywords.Bomb))),
                this.DynamicVars.Cards.IntValue, this.Owner.RunState.Rng.CombatCardGeneration);
        foreach (CardModel card in list)
        {
            if (this.IsUpgraded)
                CardCmd.Upgrade(card);
            CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Draw, this.Owner, CardPilePosition.Random));
        }

    }
}