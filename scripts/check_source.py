#!/usr/bin/env python3
"""Offline static source specification checks. Does not compile the mod."""
from pathlib import Path
import json

ROOT = Path(__file__).resolve().parents[1]
read = lambda p: (ROOT / p).read_text(encoding="utf-8-sig")
huaxue = read("Code/Cards/Huaxue.cs")
power = read("Code/Powers/HuaxuePower.cs")
form = read("Code/Cards/ChaosForm.cs")
relic = read("Code/Relics/ChaosRevelation.cs")
patch = read("Code/Patches/OrobasRewardsPatch.cs")
manifest = json.loads(read("STS2mod.json"))

tests = {
    "unique mod id": manifest["id"] == "STS2mod",
    "BaseLib 3.4.9 dependency": any(x.get("id")=="BaseLib" and x.get("min_version")=="3.4.9" for x in manifest["dependencies"]),
    "Huaxue is Ironclad rare Power": "[Pool(typeof(IroncladCardPool))]" in huaxue and "base(2, CardType.Power, CardRarity.Rare" in huaxue,
    "Huaxue upgrade costs 1": "EnergyCost.UpgradeBy(-1)" in huaxue,
    "Huaxue applies 1 stack": "PowerCmd.Apply<HuaxuePower>" in huaxue and "1m, Owner.Creature" in huaxue,
    "HP loss hook": "AfterCurrentHpChanged" in power and "delta >= 0m" in power,
    "draws per HP loss event": "CardPileCmd.Draw(new ThrowingPlayerChoiceContext(), Amount, player)" in power,
    "Chaos Form is 3-cost Ancient Skill": "base(3, CardType.Skill, CardRarity.Ancient" in form,
    "Chaos Form upgraded is Innate": "OnUpgrade()" in form and "AddKeyword(CardKeyword.Innate)" in form,
    "base Form is not upgraded": "if (IsUpgraded)\n            CardCmd.Upgrade(generated);" in form,
    "generated Form is upgraded only by Chaos Form+": form.count("CardCmd.Upgrade(generated)") == 1,
    "free this turn": "generated.SetToFreeThisTurn()" in form,
    "proper generated hand addition": "CardPileCmd.AddGeneratedCardToCombat(generated, PileType.Hand, Owner)" in form,
    "excludes current class": "c.Pool.Id != Owner.Character.CardPool.Id" in form,
    "separate RNG": "Owner.RunState.Rng.CombatCardGeneration.NextItem(candidates)" in form,
    "all seven vanilla Forms": all(f"ModelDb.Card<{name}>()" in form for name in (
        "DemonForm","SerpentForm","WraithForm","EchoForm","ReaperForm","MythicForm","VoidForm"
    )),
    "Orobas reward relic": "Rarity => RelicRarity.Ancient" in relic and "AfterObtained" in relic,
    "Orobas relic gives upgraded card": "CreateCard<ChaosForm>" in relic and "CardCmd.Upgrade(card)" in relic,
    "Orobas pool extension": '"get_OptionPool3"' in patch and "__result.Add(option)" in patch,
    "no ChaosMod override": "Fool.StartingDeck" not in patch and "Fool.StartingRelics" not in patch,
}
for locale in ("zhs","eng"):
    for group in ("cards","powers","relics"):
        path=f"STS2mod/localization/{locale}/{group}.json"
        obj=json.loads(read(path))
        tests[f"{locale} {group} localization"] = len(obj)>0
    cards=json.loads(read(f"STS2mod/localization/{locale}/cards.json"))
    tests[f"{locale} both card descriptions"]= all(k in cards for k in (
        "STS2MOD-HUAXUE.description","STS2MOD-CHAOS_FORM.description"))
    tests[f"{locale} conditional upgraded text"] = "{IfUpgraded:show:" in cards["STS2MOD-CHAOS_FORM.description"]
    relics=json.loads(read(f"STS2mod/localization/{locale}/relics.json"))
    tests[f"{locale} reward text"] = "STS2MOD-CHAOS_REVELATION.description" in relics

for label, okay in tests.items():
    print(("PASS" if okay else "FAIL") + ": " + label)
if not all(tests.values()):
    raise SystemExit(1)
print("Static checks passed. Gameplay and C# compilation are NOT verified.")
