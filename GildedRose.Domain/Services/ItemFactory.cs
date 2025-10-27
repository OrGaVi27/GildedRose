using GildedRose.Domain.Contracts;
using GildedRose.Domain.Entities;

namespace GildedRose.Domain.Services
{
    public static class ItemFactory
    {
        public static IItem CreateItem(int type, string name, int quality = 0, int sellIn = 0)
        {
            return type switch
            {
                1 => new DeppreciatingItem(name, quality, sellIn),
                2 => new AppreciatingItem(name, quality, sellIn),
                3 => new LegendaryItem(name),
                4 => new BackStagePass(name, quality, sellIn),
                5 => new ConjuredItem(name, quality, sellIn),
                _ => throw new ArgumentException("Invalid item type"),
            };
        }
    }
}
