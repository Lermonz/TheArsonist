using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Powers;

public class ApocalypseFormPower() : ModArsonistPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    // public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    // {
    //     if (!cardPlay.Card.Tags.Contains<CardTag>(ArsonistKeywords.Bomb))
    //         return;
    //     for (int i = 0; i < this.Amount; ++i)
    //     {
    //         CardModel card = (PileType.Draw.GetPile(this.Owner.Player).Cards.Where<CardModel>((Func<CardModel, bool>) (c => !c.Keywords.Contains(CardKeyword.Unplayable))).ToList<CardModel>().StableShuffle<CardModel>(this.Owner.Player.RunState.Rng.Shuffle).FirstOrDefault<CardModel>() ?? PileType.Draw.GetPile(this.Owner.Player).Cards.ToList<CardModel>().StableShuffle<CardModel>(this.Owner.Player.RunState.Rng.Shuffle).FirstOrDefault<CardModel>())!;
    //         if (card != null)
    //             await CardCmd.AutoPlay(choiceContext, card, (Creature) null);
    //     }
    // }
    
    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card.Type != CardType.Attack || oldPileType != PileType.Hand || card.Pile.Type != PileType.Play)
            return;
        Flash();
        await Cmd.CustomScaledWait(0.1f, 0.2f);
        await CardPileCmd.AutoPlayFromDrawPile(new ThrowingPlayerChoiceContext(), Owner.Player, Amount, CardPilePosition.Top, false);
    }
    
}