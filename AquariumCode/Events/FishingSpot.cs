using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aquarium.AquariumCode.Enchants;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Audio.Debug;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.TestSupport;

namespace Aquarium.AquariumCode.Events;

public class FishingSpot():  CustomEventModel()
{
  
  public override bool IsAllowed(IRunState runState)
  {
    return runState.Players.All<Player>((Func<Player, bool>) (p => CardPile.Get(PileType.Deck, p).Cards.Any<CardModel>(new Func<CardModel, bool>(((EnchantmentModel) ModelDb.Enchantment<Limited>()).CanEnchant)))) && runState.Players.All<Player>((Func<Player, bool>) (p => CardPile.Get(PileType.Deck, p).Cards.Any<CardModel>(new Func<CardModel, bool>(((EnchantmentModel) ModelDb.Enchantment<Barbed>()).CanEnchant))));
  }
  public override List<(string, string)> Localization => LocManager.Instance.Language switch
  { _ => new EventLoc("Fishing Spot", 
      new EventPageLoc("INITIAL", "You stumble to a dead end pier while running from a horde of dangerous enemies. The waters are calm.\n\nSmall frys are swishing around in the ocean below. At the edge of the dock sits a [blue]fishing rod[/blue] and a [green]small can of bait[/green]. While there's no time to sit and fish, you could nab the hook from rod, or pick up the bait.\n\nEither way, you'll keep running right after...",
        new EventOptionLoc("HOOK", "Grab the Hook", "Enchant a card with [purple]Barbed[/purple]"),
        new EventOptionLoc("BAIT", "Grab the Bait", "Enchant a card with [purple]Limited[/purple]")),
      new EventPageLoc("HOOK", "You snag the hook and make a run for it."),
      new EventPageLoc("BAIT", "You snag the bait and make a run for it.")
    )
  };
  protected override IReadOnlyList<EventOption> GenerateInitialOptions() =>
  [
    Option(Bait, HoverTipFactory.FromEnchantment<Limited>()),
    Option(Hook, HoverTipFactory.FromEnchantment<Barbed>())
  ];


  public override ActModel[] Acts => [ModelDb.Act<Underdocks>()];

  public async Task Bait()
  {
    CardModel card = (await CardSelectCmd.FromDeckForEnchantment(this.Owner,
      (EnchantmentModel)ModelDb.Enchantment<Limited>(), 1,
      new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1))).FirstOrDefault<CardModel>();
    if (card != null)
    {
      CardCmd.Enchant<Limited>(card, 1M);
      NCardEnchantVfx child = NCardEnchantVfx.Create(card);
      if (child != null)
      {
        NRun instance = NRun.Instance;
        if (instance != null)
          instance.GlobalUi.CardPreviewContainer.AddChildSafely((Godot.Node)child);
      }

      SetEventFinished(PageDescription("BAIT"));
    }
  }

  public async Task Hook()
  {
    CardModel card = (await CardSelectCmd.FromDeckForEnchantment(this.Owner,
      (EnchantmentModel)ModelDb.Enchantment<Barbed>(), 1,
      new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1))).FirstOrDefault<CardModel>();
    if (card != null)
    {
      CardCmd.Enchant<Barbed>(card, 1M);
      NCardEnchantVfx child = NCardEnchantVfx.Create(card);
      if (child != null)
      {
        NRun instance = NRun.Instance;
        if (instance != null)
          instance.GlobalUi.CardPreviewContainer.AddChildSafely((Godot.Node)child);
      }
    }

    SetEventFinished(PageDescription("HOOK"));
  }
}
