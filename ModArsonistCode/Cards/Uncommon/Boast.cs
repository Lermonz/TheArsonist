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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using ModArsonist.ModArsonistCode.Cards;

namespace ModArsonist.ModArsonistCode.Cards.Uncommon;

public class Boast() : ModArsonistCard(2,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(11, ValueProp.Move),
        new CardsVar(2),
        new PowerVar<WeakPower>(2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, play)
            .Targeting(play.Target!)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        IEnumerable<CardModel> cards = PileType.Draw.GetPile(Owner).Cards
            .Where(c =>
                c.Type == CardType.Attack && !c.Keywords.Contains(CardKeyword.Unplayable)).ToList()
            .StableShuffle(Owner.RunState.Rng.Shuffle).Take(DynamicVars.Cards.IntValue);
        if (cards.Count() < 1)
        {
            await CardPileCmd.Shuffle(choiceContext, Owner);
            cards = PileType.Draw.GetPile(Owner).Cards
                .Where(c =>
                    c.Type == CardType.Attack && !c.Keywords.Contains(CardKeyword.Unplayable)).ToList()
                .StableShuffle(Owner.RunState.Rng.Shuffle).Take(DynamicVars.Cards.IntValue);
        }
        foreach (CardModel card in cards)
        {
            if (!CombatManager.Instance.IsOverOrEnding)
            {
                if (card.TargetType == TargetType.AnyEnemy)
                {
                    Creature target = this.Owner.RunState.Rng.CombatTargets.NextItem(CombatState.HittableEnemies);
                    await CardCmd.AutoPlay(choiceContext, card, target);
                }
                else
                    await CardCmd.AutoPlay(choiceContext, card, null);
            }
            else
                break;
        }
        await PowerCmd.Apply<WeakPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars[nameof(WeakPower)].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
    }
}