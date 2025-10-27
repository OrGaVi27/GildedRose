using GildedRose.Domain.Contracts;

namespace GildedRose.Domain.Entities
{
    /// <summary>
    /// This item increases in Quality as its SellIn value approaches.
    /// </summary>
    public class BackStagePass : IItem, IVariableQuality
    {
        public string Name { get; set; }
        public int Quality { get; private set; }
        public int SellIn { get; private set; }

        public BackStagePass(string name, int quality, int sellIn)
        {
            Name = name;
            Quality = quality;
            SellIn = sellIn;
        }

        public void Age()
        {
            SellIn--;

            if (SellIn < 0)
            {
                Quality = 0;
            }
            else if (SellIn <= 5)
            {
                Quality += 3;
            }
            else if (SellIn <= 10)
            {
                Quality += 2;
            }
            if(Quality > 50)
            {
                Quality = 50;
            }
        }
    }
}
