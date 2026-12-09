using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using STS2mod.Code.Powers;

namespace STS2mod.Code.Cards;

// Rare Ironclad Power: each HP-loss event draws one card per stack.
[Pool(typeof(IroncladCardPool))]
public sealed class Huaxue : CustomCardModel
{
    public Huaxue() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    // Intentionally use the game's missing-art placeholder.
    public override string? CustomPortraitPath => CardModel.MissingPortraitPath;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<HuaxuePower>(
            choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
