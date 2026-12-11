using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Powers;

public class AmassingInventoryPower() : ModArsonistPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    public override Decimal ModifyHandDraw(Player player, Decimal count)
    {
        return player != this.Owner.Player ? count : count + (Decimal) this.Amount;
    }
    
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != this.Owner.Player)
            return;
        CardSelectorPrefs prefs = new CardSelectorPrefs(this.SelectionScreenPrompt, this.Amount);
        List<CardModel> list = (await CardSelectCmd.FromHand(choiceContext, player, prefs, null, (AbstractModel) this)).ToList<CardModel>(); 
        if (list.Count == 0)
            return;
        await CardPileCmd.Add(list, PileType.Draw, CardPilePosition.Random);
    }
    
}