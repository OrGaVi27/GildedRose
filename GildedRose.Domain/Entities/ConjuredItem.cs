using GildedRose.Domain.Contracts;

namespace GildedRose.Domain.Entities
{
    public class ConjuredItem : IItem, IVariableQuality
    {
        public string Name { get; set; }
        public int Quality { get; private set; }
        public int SellIn { get; private set; }

        public ConjuredItem(string name, int quality, int sellIn)
        {
            Name = name;
            Quality = quality;
            SellIn = sellIn;
        }

        public void Age()
        {
            SellIn--;

            if (Quality > 0)
            {
                if (SellIn < 0)
                {
                    Quality -= 4;
                }
                else
                {
                    Quality -= 2;
                }
            }
            if (Quality < 0) Quality = 0;
        }
    }
}
