using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(9, ValueProp.Move),
        new CardsVar(2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        IEnumerable<CardModel> list = CardFactory.GetDistinctForCombat(Owner,
            ModelDb.CardPool<ModArsonistCardPool>().GetUnlockedCards(Owner.UnlockState, RunState.CardMultiplayerConstraint)
                .Where((c => c.Tags.Contains(ArsonistKeywords.Bomb))),
                DynamicVars.Cards.IntValue, Owner.RunState.Rng.CombatCardGeneration);
        foreach (CardModel card in list)
        {
            if (IsUpgraded)
                CardCmd.Upgrade(card);
            CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Draw, Owner, CardPilePosition.Random));
        }

    }
}