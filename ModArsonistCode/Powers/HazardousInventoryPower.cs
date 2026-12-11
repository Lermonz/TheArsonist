using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Powers;

public class HazardousInventoryPower() : ModArsonistPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    private bool repeat = false;
    
    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card.Owner != Owner.Player || oldPileType != PileType.Draw || card.Pile.Type != PileType.Play)
        {
            repeat = false;
            return;
        }
        card.AddKeyword(CardKeyword.Exhaust);
        repeat = true;
    }

    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
    {
        return card.Owner.Creature != Owner || !repeat 
            ? playCount : playCount + Amount;
    }
    
    public override Task AfterModifyingCardPlayCount(CardModel card)
    {
        Flash();
        Cmd.CustomScaledWait(0.1f, 0.2f);
        return Task.CompletedTask;
    }
    
}