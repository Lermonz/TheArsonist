using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Commands;

public static class ArsonistCmd
{
    /// <summary>
    /// Deals damage to all creatures with Douse equal to their Douse
    /// SHOULD seach all piles and exhaust any card that has the Keyword "Ferment" on it, but actually only finds ONE ferment card then hangs in the middle of the screen
    /// </summary>
    /// <param name="choiceContext"></param>
    /// <param name="player"></param>
    public static async Task Ignite(PlayerChoiceContext choiceContext, Player player)
    {
        await ArsonistHooks.BeforeIgnite(player.Creature.CombatState, choiceContext, player);
        // if (player.HasPower<TakeCoverPower>())
        // {
        //     await CreatureCmd.GainBlock(player.Creature, new BlockVar(player.Creature.GetPower<TakeCoverPower>().Amount,ValueProp.Move), null);
        // }
        foreach (Creature creature in (IEnumerable<Creature>) player.Creature.CombatState.Creatures)
        {
            DousePower power = creature.GetPower<DousePower>();
            if (power != null)
                await power.Trigger(player);
        }
        IEnumerable<CardModel> list = player.PlayerCombatState.AllCards.Where(c=>c.Keywords.Contains(ArsonistKeywords.Ferment)).ToList();
        foreach (CardModel card in list)
        {
            if(card != null && card.Pile.Type != PileType.Exhaust)
                await CardCmd.Exhaust(choiceContext, card);
        }
        await ArsonistHooks.AfterIgnite(player.Creature.CombatState, choiceContext, player);
    }
    
    public static async Task Ferment(
        PlayerChoiceContext choiceContext,
        CardModel card,
        Player player,
        bool skipVisuals = false)
    {
        if (card.Keywords.Contains(ArsonistKeywords.Ferment))
            return;
        CardCmd.ApplyKeyword(card, ArsonistKeywords.Ferment);
        await ArsonistHooks.AfterFerment(player.Creature.CombatState, choiceContext, card, player);
        // if (CombatManager.Instance.IsOverOrEnding)
        //     return new CardPileAddResult?();
        // if (card.Owner.Creature.IsDead)
        //     return new CardPileAddResult?();
        //ICombatState combatState = card.CombatState ?? card.Owner.Creature.CombatState;
        
        //await Hook.AfterCardExhausted(combatState, choiceContext, card, causedByEthereal);
    }
}