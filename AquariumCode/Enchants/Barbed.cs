using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Aquarium.AquariumCode.Enchants;

public class Barbed: CustomEnchantmentModel
{
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get => new[] {   HoverTipFactory.FromKeyword(CardCmdPatches.Weapon)};
    }

        protected override void OnEnchant() => this.Card.AddKeyword(CardCmdPatches.Weapon);
    

}