using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Powers;

public class IgnitePower() : ModArsonistPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.None;

    // public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    // {
    //     await this.Trigger();
    // }

    // public async Task Trigger()
    // {
    //     foreach (Creature creature in (IEnumerable<Creature>) this.CombatState.Creatures)
    //     {
    //         DousePower power = creature.GetPower<DousePower>();
    //         if (power != null)
    //             await power.Trigger();
    //     }
        // foreach (CardModel card in CardPile.Get(PileType.Hand,Owner.Player)!.Cards.Where(c=>c.Keywords.Contains(ArsonistKeywords.Ferment)))
        // {
        //     // if (card == null)
        //     //     return;
        //     await CardCmd.Exhaust(null, card);
        // }
        // foreach (CardModel card in CardPile.Get(PileType.Draw,Owner.Player)!.Cards.Where(c=>c.Keywords.Contains(ArsonistKeywords.Ferment)))
        // {
        //     // if (card == null)
        //     //     return;
        //     await CardCmd.Exhaust(null, card);
        // }
        // foreach (CardModel card in CardPile.Get(PileType.Discard,Owner.Player)!.Cards.Where(c=>c.Keywords.Contains(ArsonistKeywords.Ferment)))
        // {
        //     // if (card == null)
        //     //     return;
        //     await CardCmd.Exhaust(null, card);
        // }
        // await PowerCmd.Remove((PowerModel) this);
    // }
    
}