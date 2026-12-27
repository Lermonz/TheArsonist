using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using ModArsonist.ModArsonistCode.Cards;
using ModArsonist.ModArsonistCode.Character;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Potions;

public class GunpowderGumbo() : ModArsonistPotion
{
    public override PotionRarity Rarity => PotionRarity.Rare;

    public override PotionUsage Usage => PotionUsage.CombatOnly;

    public override TargetType TargetType => TargetType.AnyPlayer;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(3)
    ];
    
    public override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<FlamingPower>()
    ];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {AssertValidForTargetedPotion(target);
        Player player = target.Player;
        foreach (CardModel card in CardFactory.GetDistinctForCombat(player,
                     ModelDb.CardPool<ModArsonistCardPool>().GetUnlockedCards(Owner.UnlockState, player.RunState.CardMultiplayerConstraint)
                         .Where(c => c.Tags.Contains(ArsonistKeywords.Bomb)), DynamicVars.Cards.IntValue, player.RunState.Rng.CombatCardGeneration))
        {
            card.SetToFreeThisTurn();
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
        }
    }
}