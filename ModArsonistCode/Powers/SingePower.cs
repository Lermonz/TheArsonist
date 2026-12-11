using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using ModArsonist.ModArsonistCode.Cards;
using ModArsonist.ModArsonistCode.Cards.Common;

namespace ModArsonist.ModArsonistCode.Powers;

public class SingePower() : TemporaryStrengthPower
{
    public override AbstractModel OriginModel => (AbstractModel) ModelDb.Card<Singe>();

    protected override bool IsPositive => false;
}