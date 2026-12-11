using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode;

public class FermentKeyword() : CustomSingletonModel(HookType.Combat)
{
    public async Task Trigger(PlayerChoiceContext choiceContext,Creature? applier)
    {
        foreach (CardModel card in CardPile.Get(PileType.Hand,applier.Player)!.Cards.Where(c=>c.Keywords.Contains(ArsonistKeywords.Ferment)))
        {
            if (card == null)
                return;
            CardPileAddResult? result = await CardCmd.Exhaust(choiceContext, card);
        }
        foreach (CardModel card in CardPile.Get(PileType.Draw,applier.Player)!.Cards.Where(c=>c.Keywords.Contains(ArsonistKeywords.Ferment)))
        {
            if (card == null)
                return;
            CardPileAddResult? result = await CardCmd.Exhaust(choiceContext, card);
        }
        foreach (CardModel card in CardPile.Get(PileType.Discard,applier.Player)!.Cards.Where(c=>c.Keywords.Contains(ArsonistKeywords.Ferment)))
        {
            if (card == null)
                return;
            CardPileAddResult? result = await CardCmd.Exhaust(choiceContext, card);
        }
    }
}