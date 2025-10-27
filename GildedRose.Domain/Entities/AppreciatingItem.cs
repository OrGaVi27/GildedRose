using GildedRose.Domain.Contracts;

namespace GildedRose.Domain.Entities
{
    /// <summary>
    /// This item gain quality as they age, gaining quality at double the rate as they pass their sell date.
    /// </summary>
    public class AppreciatingItem : IItem, IVariableQuality
    {
        public string Name { get; set; }
        public int Quality { get; private set; }
        public int SellIn { get; private set; }

        public AppreciatingItem(string name, int quality, int sellIn)
        {
            Name = name;
            Quality = quality;
            SellIn = sellIn;
        }

        public void Age()
        {
            SellIn--;

            if (Quality < 50)
            {
                if (SellIn < 0)
                {
                    Quality += 2;
                }
                else
                {
                    Quality++;
                }
            }
            if (Quality > 50) Quality = 50;
        }
    }
}
