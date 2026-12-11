using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using ModArsonist.ModArsonistCode.Character;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Powers;

public class StashOfExplosivesPower() : ModArsonistPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    // public override async Task BeforeHandDraw(
    //     Player player,
    //     PlayerChoiceContext choiceContext,
    //     ICombatState combatState)
    // {
    //     if (player != this.Owner.Player)
    //         return;
    //     IReadOnlyList<CardPileAddResult> card = await CardPileCmd.AddGeneratedCardsToCombat((IEnumerable<CardModel>) CardFactory.GetDistinctForCombat(player,
    //         ModelDb.CardPool<ModArsonistCardPool>().GetUnlockedCards(player.UnlockState, player.RunState.CardMultiplayerConstraint)
    //             .Where<CardModel>((Func<CardModel, bool>) (c => c.Tags.Contains<CardTag>(ArsonistKeywords.Bomb))),
    //         this.Amount, player.RunState.Rng.CombatCardGeneration).ToList<CardModel>(), PileType.Hand, this.Owner.Player); 
    //     this.Flash();
    // }

    public override int DisplayAmount
  {
    get => Math.Max(0, this.Amount - this.GetInternalData<StashOfExplosivesPower.Data>().bombsPlayed);
  }

  protected override object InitInternalData() => (object) new StashOfExplosivesPower.Data();

  public override Task AfterApplied(Creature? applier, CardModel? cardSource)
  {
    this.SetBombsPlayed(CombatManager.Instance.History.Entries.OfType<CardPlayStartedEntry>().Count<CardPlayStartedEntry>((Func<CardPlayStartedEntry, bool>) (e => e.CardPlay.Card.Type == CardType.Attack && e.CardPlay.Player == this.Owner.Player && e.CardPlay.Resources.EnergyValue == 0 && e.HappenedThisTurn(this.CombatState))));
    return Task.CompletedTask;
  }
  
  public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
  {
    if (cardPlay.Card.Owner.Creature != this.Owner || !cardPlay.Card.Tags.Contains(ArsonistKeywords.Bomb) || cardPlay.Card.IsDupe || this.GetInternalData<StashOfExplosivesPower.Data>().bombsPlayed >= this.Amount)
      return;
    CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(cardPlay.Card.CreateClone(), PileType.Draw, this.Owner.Player, CardPilePosition.Random), 1.5f);
    this.Flash();
    this.SetBombsPlayed(this.GetInternalData<StashOfExplosivesPower.Data>().bombsPlayed + 1);
    this.InvokeDisplayAmountChanged();
  }

  // public override CardLocation ModifyCardPlayResultLocation(
  //   CardModel card,
  //   bool isAutoPlay,
  //   ResourceInfo resources,
  //   CardLocation location)
  // {
  //   if (card.Owner.Creature != this.Owner || !card.Tags.Contains(ArsonistKeywords.Bomb) || card.IsDupe || this.GetInternalData<StashOfExplosivesPower.Data>().bombsPlayed >= this.Amount)
  //     return location;
  //   location.pileType = PileType.Draw;
  //   location.position = CardPilePosition.Random;
  //   location.player = this.Owner.Player;
  //   return location;
  // }
  //
  // public override Task AfterModifyingCardPlayResultLocation(CardModel card, CardLocation location)
  // {
  //   this.Flash();
  //   this.SetBombsPlayed(this.GetInternalData<StashOfExplosivesPower.Data>().bombsPlayed + 1);
  //   this.InvokeDisplayAmountChanged();
  //   return Task.CompletedTask;
  // }

  public override Task AfterSideTurnStart(
    CombatSide side,
    IReadOnlyList<Creature> participants,
    ICombatState combatState)
  {
    if (!participants.Contains<Creature>(this.Owner))
      return Task.CompletedTask;
    this.SetBombsPlayed(0);
    this.InvokeDisplayAmountChanged();
    return Task.CompletedTask;
  }

  public void SetBombsPlayed(int value)
  {
    this.GetInternalData<StashOfExplosivesPower.Data>().bombsPlayed = value;
    this.InvokeDisplayAmountChanged();
  }

  public class Data
  {
    public int bombsPlayed;
  }
}