using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using STS2mod.Code.Cards;

namespace STS2mod.Code.Relics;

// New Orobas reward. It is obtained once; the upgraded card remains in deck.
[Pool(typeof(SharedRelicPool))]
public sealed class ChaosRevelation : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override bool HasUponPickupEffect => true;

    // Temporary base-game icon. No custom art is required for compilation.
    public override string PackedIconPath => ModelDb.Relic<MegaCrit.Sts2.Core.Models.Relics.PrismaticGem>().PackedIconPath;
    protected override string PackedIconOutlinePath =>
        ImageHelper.GetImagePath("atlases/relic_outline_atlas.sprites/prismatic_gem.tres");
    protected override string BigIconPath =>
        ImageHelper.GetImagePath("relics/prismatic_gem.png");

    public override async Task AfterObtained()
    {
        CardModel card = Owner.RunState.CreateCard<ChaosForm>(Owner);
        CardCmd.Upgrade(card); // Chaos Form+ is Innate.
        CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(card, PileType.Deck));
    }
}
