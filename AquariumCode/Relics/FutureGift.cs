using Aquarium.AquariumCode.Character;
using Aquarium.AquariumCode.Relics;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Rooms;

namespace Aquarium.AquariumCode.Relics;

  
[Pool(typeof(AquariumRelicPool))]
public class FutureGift() : AquariumRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Event;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(150)];
    private int RoomsPassed;
    public override int DisplayAmount
    {
        get =>  RoomsPassed>=4 ? 4  : RoomsPassed;
    }
   
    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        
        if (this.Owner.Creature.IsDead)
            return;
        MapPoint currentMapPoint = this.Owner.RunState.CurrentMapPoint;
        if ((currentMapPoint != null ? (currentMapPoint.PointType != MapPointType.Unknown ? 1 : 0) : 1) != 0 || this.Owner.RunState.CurrentRoomCount > 1)
            return;
        RoomsPassed++;
        if (RoomsPassed >= 4)
        {
            this.Status = RelicStatus.Disabled;
            await PlayerCmd.GainGold(this.DynamicVars.Gold.BaseValue, this.Owner);
            this.Flash();
        }
        
    }
    
}