using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ModArsonist.ModArsonistCode.Commands;

public interface IBeforeIgnite
{
    public Task BeforeIgnite(
        PlayerChoiceContext choiceContext,
        Player player
    );
}