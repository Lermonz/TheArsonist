using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ModArsonist.ModArsonistCode.Commands;

public interface IAfterFerment
{
    public Task AfterFerment(
        PlayerChoiceContext choiceContext,
        CardModel card,
        Player player
    );
}