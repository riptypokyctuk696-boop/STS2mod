using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;

namespace STS2mod.Code.Cards;

// Only Chaos Form+ is awarded by the Orobas relic.
// The base card generates a normal Form. Chaos Form+ gains Innate and
// upgrades the generated Form before granting free play for this turn.
[Pool(typeof(ColorlessCardPool))]
public sealed class ChaosForm : CustomCardModel
{
    public ChaosForm() : base(3, CardType.Skill, CardRarity.Ancient, TargetType.Self)
    {
    }

    public override string? CustomPortraitPath => CardModel.MissingPortraitPath;

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // Explicitly enumerate native Form cards. The game's normal combat card
        // generator excludes Ancient rarity, including Wraith Form.
        CardModel[] allForms =
        [
            ModelDb.Card<DemonForm>(),    // Ironclad
            ModelDb.Card<SerpentForm>(),  // Silent
            ModelDb.Card<WraithForm>(),   // Silent; Ancient
            ModelDb.Card<EchoForm>(),     // Defect
            ModelDb.Card<ReaperForm>(),   // Necrobinder
            ModelDb.Card<MythicForm>(),   // Regent
            ModelDb.Card<VoidForm>()      // Fool
        ];

        CardModel[] candidates = allForms
            .Where(c => c.Pool.Id != Owner.Character.CardPool.Id)
            .ToArray();

        if (candidates.Length == 0)
            return;

        // Run RNG makes results deterministic for replay/multiplayer.
        CardModel? selected = Owner.RunState.Rng.CombatCardGeneration.NextItem(candidates);
        if (selected is null)
            return;

        // Create in the combat state so the new card has the correct owner,
        // scope, and generated-card history.
        CardModel generated = Owner.Creature.CombatState.CreateCard(selected, Owner);
        if (IsUpgraded)
            CardCmd.Upgrade(generated);
        generated.SetToFreeThisTurn(); // Energy AND stars, this turn only.
        await CardPileCmd.AddGeneratedCardToCombat(generated, PileType.Hand, Owner);
    }
}
