using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ModArsonist.ModArsonistCode.Commands;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Powers;

public class AutoFusePower() : ModArsonistPower
{
    // public override PowerType Type =>
    //     PowerType.Buff;
    //
    // public override PowerStackType StackType =>
    //     PowerStackType.Counter;
    //
    // public override async Task AfterShuffle(PlayerChoiceContext choiceContext, Player shuffler)
    // {
    //     if (shuffler != this.Owner.Player)
    //         return;
    //     this.Flash();
    //     for (int i = 0; i < this.Amount; ++i)
    //     {
    //         await ArsonistCmd.Ignite(choiceContext, shuffler);
    //     }
    // }
  public const int _baseCardsLeft = 5;
  public const string _cardsLeftKey = "CardsLeft";
  private int _cardTimer = 15;

  public override PowerType Type => PowerType.Buff;

  public override PowerStackType StackType => PowerStackType.Counter;

  public override int DisplayAmount => DynamicVars["CardsLeft"].IntValue;

  public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
  
  protected override IEnumerable<DynamicVar> CanonicalVars => [
    new DynamicVar("CardsLeft",15)
  ];

  protected override object InitInternalData() => (object) new AutoFusePower.Data();

  public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
  {
    Data data;
    if (cardPlay.Card.Owner != Owner.Player)
    {
      data = (AutoFusePower.Data) null;
    }
    else
    {
      data = GetInternalData<AutoFusePower.Data>();
      if (data.alreadyApplied)
      {
        --DynamicVars["CardsLeft"].BaseValue;
        InvokeDisplayAmountChanged();
        if (DynamicVars["CardsLeft"].IntValue <= 0)
        {
          await Cmd.Wait(0.5f);
          await ArsonistCmd.Ignite(choiceContext, cardPlay.Player);
          DynamicVars["CardsLeft"].BaseValue = _cardTimer;
        }
      }
      InvokeDisplayAmountChanged();
      data.alreadyApplied = true;
      data = (AutoFusePower.Data) null;
    }
  }

  public void SetCardTimer(Decimal cards)
  {
    AssertMutable();
    DynamicVars["CardsLeft"].BaseValue = cards;
    _cardTimer = (int) cards;
  }

  public class Data
  {
    /// <summary>
    /// We track this so we don't count the AUTO-FUSE card towards itself.
    /// </summary>
    public bool alreadyApplied;
  }
    
}