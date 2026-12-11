using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Extensions;
using BaseLib.Hooks;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Powers;

public class DousePower() : ModArsonistPower
{
    public override PowerType Type =>
        PowerType.Debuff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public async Task Trigger(Player player)
    {
        bool powderKeg = player.HasPower<PowderKegPower>();
        await CreatureCmd.Damage(
            new ThrowingPlayerChoiceContext(), 
            Owner, 
            Amount * (powderKeg ? (1+(Decimal)player.Creature.GetPowerAmount<PowderKegPower>()/100) : 1), 
            ValueProp.Move | ValueProp.Unpowered, 
            null, 
            null);
    }
    
    public override IEnumerable<HealthBarForecastSegment> GetHealthBarForecastSegments(HealthBarForecastContext context)
    {
        if (Amount > 0) 
        {
            return Owner.CombatState == null ? base.GetHealthBarForecastSegments(context) : 
                [new HealthBarForecastSegment(
                    Amount, new Color(0x8a8a8aFF), HealthBarForecastDirection.FromRight)]; // change the color to whatever you want the color of bar to be or whatever
        }
        return base.GetHealthBarForecastSegments(context); //default, aka, no health forecast. you won't need this if you don't do the if statement
    }
}