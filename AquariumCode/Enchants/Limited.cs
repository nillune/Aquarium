using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;

namespace Aquarium.AquariumCode.Enchants;

public class Limited: CustomEnchantmentModel
{
    
protected override IEnumerable<IHoverTip> ExtraHoverTips
{
    get => new[] {   HoverTipFactory.FromKeyword(CardKeyword.Exhaust)};
}

protected override void OnEnchant() => this.Card.AddKeyword(CardKeyword.Exhaust);
    

}