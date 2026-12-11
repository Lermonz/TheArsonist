using System;
using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using ModArsonist.ModArsonistCode.Relics;

namespace ModArsonist.ModArsonistCode.Relics;

public class BallBearings() : ModArsonistRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Uncommon;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("ExtraDamage", 5)
    ];

    public override Decimal ModifyDamageAdditive(Creature? target, Decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        return !props.IsPoweredAttack() || cardSource == null || !cardSource.Tags.Contains(ArsonistKeywords.Bomb) || dealer != Owner.Creature && cardSource.Owner != Owner ? 0 : DynamicVars["ExtraDamage"].BaseValue;
    }
}