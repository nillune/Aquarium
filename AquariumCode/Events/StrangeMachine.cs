using Aquarium.AquariumCode.Cards.Curse;
using Aquarium.AquariumCode.Enchants;
using Aquarium.AquariumCode.Relics;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Gold;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Runs;

namespace Aquarium.AquariumCode.Events;

public class StrangeMachine():  CustomEventModel()
{
  
  public override bool IsAllowed(IRunState runState)
  {
    return runState.CurrentActIndex == 1 && runState.Players.All<Player>((Func<Player, bool>) (p => (Decimal) p.Gold >= 60));
  }
  protected override IEnumerable<DynamicVar> CanonicalVars =>
  [
    new HpLossVar(6),
    new GoldVar(0),
    new StringVar("Curse", ModelDb.Card<Paradox>().Title)
  ];

  public override void CalculateVars()
  {
    DynamicVars.Gold.BaseValue = Rng.NextInt(40, 55);
  }
  public override List<(string, string)> Localization => LocManager.Instance.Language switch
  { _ => new EventLoc("Strange Machine?", 
      new EventPageLoc("INITIAL", "Stomping through a field of dead bugs, the shine of something metallic catches your eye. In the distance is a pile of silvery machine parts, all yet to be constructed. This thing definitely belongs to someone...\n\nYou approach the disorganized pieces, a beautiful blue orb made of crystal lies at the center of the pile. This must be the power source. You could steal it, but it would be nice to leave a little something for whoever this belongs to. Maybe they would repay it later?",
        new EventOptionLoc("MONEY", "Leave Some Money", "Lose [blue]{Gold}[/blue] [gold]Gold[/gold]. Gain a Future Gift."),
        new EventOptionLoc("STEAL", "Leave Some Money", "Remove [blue]3[/blue] cards from your deck. Add a [red]Paradox[/red] to your deck")),
      new EventPageLoc("MONEY", "They will be glad to see that when they come back..."),
      new EventPageLoc("STEAL", "You feel a heavy burden weigh on yourself as you pocket the crystal, a pain seethes through you like you just tried to catch an infinitely speeding object. It worsens and worsens as you kneel onto the floor, then it stops. As if by an incomprehensible correction, the pain halted instantly. The machine parts are gone. Your crystal is gone. Your bag feels a little bit lighter.")
    )
  };
  protected override IReadOnlyList<EventOption> GenerateInitialOptions() =>
  [
    Option(Steal, HoverTipFactory.FromCardWithCardHoverTips<Paradox>() ),
    Option(Money, HoverTipFactory.FromRelic<FutureGift>())
  ];


  //public override ActModel[] Acts => [ModelDb.Act<Underdocks>()];

  public async Task Steal()
  {
    CardSelectorPrefs prefs = new CardSelectorPrefs(CardSelectorPrefs.RemoveSelectionPrompt, 3);
    await CardPileCmd.RemoveFromDeck((IReadOnlyList<CardModel>) (await CardSelectCmd.FromDeckForRemoval(this.Owner, prefs)).ToList<CardModel>());
    CardModel deck = await CardPileCmd.AddCurseToDeck<Paradox>(this.Owner);
    SetEventFinished(PageDescription("STEAL"));
  }

  public async Task Money()
  {

    await PlayerCmd.LoseGold((Decimal) this.DynamicVars.Gold.IntValue, this.Owner, GoldLossType.Spent);
    FutureGift futureGift = await RelicCmd.Obtain<FutureGift>(this.Owner);

  SetEventFinished(PageDescription("MONEY"));
  }
}