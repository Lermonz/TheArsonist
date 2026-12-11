using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ModArsonist.ModArsonistCode.Commands;

public static class ArsonistHooks
{
    // private static async Task Dispatch<T>(
    //     ICombatState combatState,
    //     PlayerChoiceContext choiceContext,
    //     Func<T, Task> action)
    //     where T : class
    // {
    //     foreach (T listener in combatState.IterateHookListeners().OfType<T>())
    //     {
    //         AbstractModel model = (AbstractModel)(object)listener;
    //
    //         choiceContext.PushModel(model);
    //         await action(listener);
    //         choiceContext.PopModel(model);
    //     }
    // }
    public static async Task BeforeIgnite(ICombatState combatState,
        PlayerChoiceContext choiceContext,
        Player player)
    {
        foreach (IBeforeIgnite listener in combatState.IterateHookListeners().OfType<IBeforeIgnite>())
        {
            await listener.BeforeIgnite(choiceContext, player);
        }
        // return Dispatch<IBeforeIgnite>(
        //     combatState,
        //     choiceContext,
        //     listener => listener.BeforeIgnite(
        //         choiceContext,
        //         player));
    }
    
    public static async Task AfterIgnite(ICombatState combatState,
        PlayerChoiceContext choiceContext,
        Player player)
    {
        foreach (IAfterIgnite listener in combatState.IterateHookListeners().OfType<IAfterIgnite>())
        {
            await listener.AfterIgnite(choiceContext, player);
        }
        // return Dispatch<IAfterIgnite>(
        //     combatState,
        //     choiceContext,
        //     listener => listener.AfterIgnite(
        //         choiceContext,
        //         player));
    }

    public static async Task AfterFerment(ICombatState combatState,
        PlayerChoiceContext choiceContext, CardModel card,
        Player player)
    {
        foreach (IAfterFerment listener in combatState.IterateHookListeners().OfType<IAfterFerment>())
        {
            await listener.AfterFerment(choiceContext, card, player);
        }
    }

}