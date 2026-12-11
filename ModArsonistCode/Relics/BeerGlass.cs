using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using ModArsonist.ModArsonistCode.Powers;
using ModArsonist.ModArsonistCode.Relics;

namespace ModArsonist.ModArsonistCode.Relics;

public class BeerGlass() : ModArsonistRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Uncommon;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<DousePower>(3)
    ];
    
    private bool _usedThisTurn = false;
    
    public bool UsedThisTurn
    {
        get => this._usedThisTurn;
        set
        {
            this.AssertMutable();
            this._usedThisTurn = value;
        }
    }
    
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if (amount == 0 || power.GetTypeForAmount(amount) != PowerType.Debuff || power.Owner != this.Owner.Creature ||
            power is ITemporaryPower || applier != this.Owner.Creature || this.UsedThisTurn)
            return;
        this.Flash();
        this.UsedThisTurn = true;
        await Cmd.CustomScaledWait(0.15f, 0.3f);
        foreach (Creature hittableEnemy in (IEnumerable<Creature>)this.Owner.Creature.CombatState.HittableEnemies)
        {
            await PowerCmd.Apply<DousePower>(
                choiceContext,
                hittableEnemy,
                DynamicVars[nameof(DousePower)].BaseValue,
                this.Owner.Creature,
                null);
        }
    }
    
    public override Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains<Creature>(this.Owner.Creature))
            return Task.CompletedTask;
        this.UsedThisTurn = false;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom _)
    {
        this.UsedThisTurn = false;
        return Task.CompletedTask;
    }
}