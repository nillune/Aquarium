using Aquarium.AquariumCode.Extensions;
using BaseLib.Abstracts;
using BaseLib.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Aquarium.AquariumCode.Powers;


public class FingerGunsPower : CustomPowerModel
{

    public override string CustomPackedIconPath
    {
        get
        {
            var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();

            return ResourceLoader.Exists(path) ? path : "power.png".PowerImagePath();
        }
    }

    public override string CustomBigIconPath
    {
        get
        {
            var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();

            return ResourceLoader.Exists(path) ? path : "power.png".BigPowerImagePath();
        }
    }


    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterCardExhausted(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool _)
    {
        if (card.Keywords.Contains(CardCmdPatches.Weapon))
        {
            foreach (Creature teammate in this.CombatState.GetTeammatesOf(this.Owner)
                         .Where<Creature>((Func<Creature, bool>)(c => c != null && c.IsAlive && c.IsPlayer)))
            {
                //MainFile.Logger.Info(this.Owner.Creature.Name + "     PLAYER NAME!!!!! LOOK AT THIS!!!     " + creature.Name);
                //hilariousJoke.Owner.Creature.Name
                if (this.Owner != teammate)
                {
                    foreach (CardModel card2 in CardFactory.GetForCombat(teammate.Player,
                                 this.Owner.Player.Character.CardPool
                                     .GetUnlockedCards(teammate.Player.UnlockState,
                                         teammate.Player.RunState.CardMultiplayerConstraint)
                                     .Where<CardModel>((Func<CardModel, bool>)(c => { return c.Title == card.Title; })),
                                 1,
                                 teammate.Player.RunState.Rng.CombatCardGeneration))
                    {
                        if (card.IsUpgraded)
                        {
                            CardCmd.Upgrade(card2);
                        }
                        card2.SetToFreeThisTurn();
                        CardPileAddResult combat =
                            await CardPileCmd.AddGeneratedCardToCombat(card2, PileType.Hand, this.Owner.Player);
                    }
                }


            }
        }
    }
}