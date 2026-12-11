using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using ModArsonist.ModArsonistCode.Cards;

namespace ModArsonist.ModArsonistCode.Cards.Common;

public class Lob() : ModArsonistCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(5,ValueProp.Move),
        new CardsVar(1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        IEnumerable<CardModel> cards = PileType.Draw.GetPile(Owner).Cards
            .Where((Func<CardModel, bool>)(c =>
                c.Type == CardType.Attack && !c.Keywords.Contains(CardKeyword.Unplayable))).ToList()
            .StableShuffle(Owner.RunState.Rng.Shuffle).Take(DynamicVars.Cards.IntValue);
        if (cards.Count() < 1)
        {
            await CardPileCmd.Shuffle(choiceContext, Owner);
            cards = PileType.Draw.GetPile(Owner).Cards
                .Where((Func<CardModel, bool>)(c =>
                    c.Type == CardType.Attack && !c.Keywords.Contains(CardKeyword.Unplayable))).ToList()
                .StableShuffle(Owner.RunState.Rng.Shuffle).Take(DynamicVars.Cards.IntValue);
        }
        foreach (CardModel card in cards)
        {
            
            if (!CombatManager.Instance.IsOverOrEnding)
            {
                if (card.TargetType == TargetType.AnyEnemy)
                {
                    Creature target = Owner.RunState.Rng.CombatTargets.NextItem(CombatState.HittableEnemies);
                    await CardCmd.AutoPlay(choiceContext, card, target);
                }
                else
                    await CardCmd.AutoPlay(choiceContext, card, null);
            }
            else
                break;
        }
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars.Block.UpgradeValueBy(3);
    }
}