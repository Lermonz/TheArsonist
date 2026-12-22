using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using ModArsonist.ModArsonistCode.Cards;
using ModArsonist.ModArsonistCode.Cards.Status;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Cards.Common;

public class Wildfire() : ModArsonistCard(0,
    CardType.Skill, CardRarity.Common,
    TargetType.AnyEnemy)
{
    //public override TargetType TargetType => !this.IsUpgraded ? TargetType.AnyEnemy : TargetType.AllEnemies;
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<FlamingPower>(4)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<FlamingPower>(),
        HoverTipFactory.FromCard<Scorch>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // if (!this.IsUpgraded)
        // {
        //     await PowerCmd.Apply<BurnPower>(
        //         choiceContext,
        //         play.Target,
        //         DynamicVars[nameof(BurnPower)].BaseValue,
        //         Owner.Creature,
        //         this);
        // }
        // else
        // {
            await PowerCmd.Apply<FlamingPower>(
                choiceContext,
                play.Target!,
                DynamicVars[nameof(FlamingPower)].BaseValue,
                Owner.Creature,
                this);
            CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(CombatState.CreateCard<Scorch>(Owner), PileType.Draw, Owner, CardPilePosition.Random));
            // }
            //CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(this.CreateClone(), PileType.Discard, this.Owner), 2.2f);
    }
    // protected override CardLocation GetResultLocationForCardPlay()
    // {
    //     CardLocation locationForCardPlay = base.GetResultLocationForCardPlay();
    //     if (locationForCardPlay.pileType == PileType.Discard)
    //     {
    //         locationForCardPlay.pileType = PileType.Draw;
    //         locationForCardPlay.position = CardPilePosition.Random;
    //     }
    //     return locationForCardPlay;
    // }
    
    protected override void OnUpgrade()
    {
        DynamicVars[nameof(FlamingPower)].UpgradeValueBy(1);
    }
}