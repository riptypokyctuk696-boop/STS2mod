using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace STS2mod.Code.Powers;

public sealed class HuaxuePower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Reuse an existing vanilla icon until the custom art is provided.
    public override string? CustomPackedIconPath =>
        ModelDb.Power<RupturePower>().PackedIconPath;

    public override async Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        // Actual HP reduction only, regardless of its cause or whose turn it is.
        // One call for a loss event, not one call per HP.
        if (creature != Owner || delta >= 0m ||
            Owner.IsDead || !CombatManager.Instance.IsInProgress)
            return;

        var player = Owner.Player;
        if (player is null || Amount <= 0)
            return;

        await CardPileCmd.Draw(new ThrowingPlayerChoiceContext(), Amount, player);
    }
}
