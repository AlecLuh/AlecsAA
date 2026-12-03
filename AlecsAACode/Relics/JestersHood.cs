using AlecsAA.AlecsAACode.Enchantments;
using AlecsAA.AlecsAACode.Relics;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace AlecsAA.AlecsAACode.Relics;

[Pool(typeof(FoolRelicPool))]
public class JestersHood() : AlecsAARelic
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        .. HoverTipFactory.FromEnchantment<WahNote>(),
        .. HoverTipFactory.FromEnchantment<ChoNote>(),
        .. HoverTipFactory.FromEnchantment<KiNote>()
    ];

    public override async Task AfterObtained()
    {
        CardSelectorPrefs prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1);
        WahNote wahEnchantment = ModelDb.Enchantment<WahNote>();
        ChoNote choEnchantment = ModelDb.Enchantment<ChoNote>();
        KiNote kiEnchantment = ModelDb.Enchantment<KiNote>();

        foreach (CardModel item in await CardSelectCmd.FromDeckForEnchantment(Owner, wahEnchantment, 1, prefs))
        {
            CardCmd.Enchant(wahEnchantment.ToMutable(), item, 1m);
            CardCmd.Preview(item);
        }
        foreach (CardModel item in await CardSelectCmd.FromDeckForEnchantment(Owner, choEnchantment, 1, prefs))
        {
            CardCmd.Enchant(choEnchantment.ToMutable(), item, 1m);
            CardCmd.Preview(item);
        }
        foreach (CardModel item in await CardSelectCmd.FromDeckForEnchantment(Owner, kiEnchantment, 1, prefs))
        {
            CardCmd.Enchant(kiEnchantment.ToMutable(), item, 1m);
            CardCmd.Preview(item);
        }
    }
}