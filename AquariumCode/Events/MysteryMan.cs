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
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Audio.Debug;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.TestSupport;

namespace Aquarium.AquariumCode.Events;

public class MysteryMan():  CustomEventModel()
{
  
  public override bool IsAllowed(IRunState runState)
  {
    return runState.Players.All<Player>((Func<Player, bool>) (p => p.Potions.Count<PotionModel>() >= 66));
  }
  public override List<(string, string)> Localization => LocManager.Instance.Language switch
  { _ => new EventLoc("Mystery Man", 
      new EventPageLoc("INITIAL", "Well, there is a man here.\nHe offered you something.",
        new EventOptionLoc("TAKE", "Yes", ""),
        new EventOptionLoc("DENY", "No", "")),
      new EventPageLoc("TAKE", "You received an Egg.\nWell, there is not a man here."),
      new EventPageLoc("DENY", "Then he needn't be here.\nWell, there is not a man here.")
    )
  };
  protected override IReadOnlyList<EventOption> GenerateInitialOptions() =>
  [
    Option(Take),
    Option(Deny)
  ];
  private int? _ambienceHandle;
  private int? AmbienceHandle
  {
    get => this._ambienceHandle;
    set
    {
      this.AssertMutable();
      this._ambienceHandle = value;
    }
  }
  protected override void OnEventFinished() => this.StopAudio();

  private void StopAudio()
  {
    if (!this.AmbienceHandle.HasValue)
      return;
    NDebugAudioManager.Instance.Stop(this.AmbienceHandle.Value);
    this.AmbienceHandle = new int?();
  }
  protected override Task BeforeEventStarted(bool isPreFinished)
  {
    if (LocalContext.IsMe(this.Owner) && TestMode.IsOff)
      this.AmbienceHandle = new int?(NDebugAudioManager.Instance.Play("man.ogg"));
    return Task.CompletedTask;
  }
  public async Task Take()
  {
    SetEventFinished(PageDescription("TAKE"));
  }

  public async Task Deny()
  {
    SetEventFinished(PageDescription("DENY"));
  }
}
