using GildedRose.Domain.Contracts;

namespace GildedRose.Domain.Entities
{
    /// <summary>
    /// This item loose quality as they age, losing quality at double the rate as they pass their sell date.
    /// </summary>
    public class DeppreciatingItem : IItem, IVariableQuality
    {
        public string Name { get; set; }
        public int Quality { get; private set; }
        public int SellIn { get; private set; }

        public DeppreciatingItem(string name, int quality, int sellIn) 
        {
            Name = name;
            Quality = quality;
            SellIn = sellIn;
        }

        public void Age()
        {
            SellIn--;

            if(Quality > 0)
            {
                if (SellIn < 0)
                {
                    Quality -= 2;
                }
                else
                {
                    Quality -= 1;
                }
            }
            if (Quality < 0) Quality = 0;
        }
    }
}
