using AlecsAA.AlecsAACode.Relics;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace AlecsAA.AlecsAACode.Enchantments;

public class WahNote : AlecsAAEnchantment
{
    public override bool ShowAmount => false;
    
    public override bool CanEnchant(CardModel card)
    {
        if (card.Enchantment != null)
        {
            return false;
        }

        return !card.Tags.Contains(CardTag.Wah);
    }
}