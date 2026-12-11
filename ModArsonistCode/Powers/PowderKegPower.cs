using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using ModArsonist.ModArsonistCode.Commands;
using ModArsonist.ModArsonistCode.Powers;

namespace ModArsonist.ModArsonistCode.Powers;

public class PowderKegPower() : ModArsonistPower, IAfterIgnite
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<DousePower>(0)
    ];
    
    public async Task AfterIgnite(PlayerChoiceContext choiceContext, Player player)
    {
        this.Flash();
        await Cmd.CustomScaledWait(0.1f, 0.2f);
        foreach (Creature creature in this.CombatState.Creatures)
        {
            int fullDouse = creature.GetPowerAmount<DousePower>();
            if (fullDouse > -this.DynamicVars[nameof(DousePower)].BaseValue)
            {
                await PowerCmd.Apply<DousePower>(
                    new ThrowingPlayerChoiceContext(),
                    creature,
                    this.DynamicVars[nameof(DousePower)].BaseValue,
                    this.Owner,
                    null);
            }
            else
            {
                await PowerCmd.Remove<DousePower>(creature);
            }
        }
    }
    
    public void IncrementDouseRemove()
    {
        this.AssertMutable();
        this.DynamicVars[nameof(DousePower)].BaseValue -= 6;
    }
}