using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using ModArsonist.ModArsonistCode.Cards;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Cards;

[Pool(typeof(TokenCardPool))]
public class PropaneTank() : ModArsonistCard(0,
    CardType.Skill, CardRarity.Token,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<DousePower>(9)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<DousePower>()
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];
    
    public static async Task<IEnumerable<PropaneTank>> CreateInHand(
        Player owner,
        int amount,
        ICombatState combatState,
        Player? creator = null)
    {
        IEnumerable<PropaneTank> propaneTanks = PropaneTank.Create(owner, amount, combatState);
        IReadOnlyList<CardPileAddResult> combat = await CardPileCmd.AddGeneratedCardsToCombat(propaneTanks, PileType.Hand, creator ?? owner);
        IEnumerable<PropaneTank> inHand = propaneTanks;
        propaneTanks = (IEnumerable<PropaneTank>) null;
        return inHand;
    }
    
    public static IEnumerable<PropaneTank> Create(Player owner, int amount, ICombatState combatState)
    {
        List<PropaneTank> propaneTankList = new List<PropaneTank>();
        for (int index = 0; index < amount; ++index)
            propaneTankList.Add(combatState.CreateCard<PropaneTank>(owner));
        return (IEnumerable<PropaneTank>) propaneTankList;
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<DousePower>(
            choiceContext,
            play.Target,
            DynamicVars[nameof(DousePower)].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars[nameof(DousePower)].UpgradeValueBy(3);
    }
}