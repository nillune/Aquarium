using Aquarium.AquariumCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Aquarium.AquariumCode.Cards.Curse;


public class Paradox() : AquariumCard(-1,
    CardType.Curse, CardRarity.Curse,
    TargetType.None)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];
    public override IEnumerable<CardKeyword> CanonicalKeywords=> [CardKeyword.Unplayable, CardKeyword.Eternal];
    
    public override bool HasTurnEndInHandEffect => true;
    public override int MaxUpgradeLevel => 0;
    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(this.CreateClone(), PileType.Draw, this.Owner), 2.2f);
    }

    protected override void OnUpgrade()
    {

    }
}