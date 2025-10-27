using GildedRose.Domain.Contracts;

namespace GildedRose.Domain.Entities
{
    /// <summary>
    /// This item value does not change over time.
    /// </summary>
    public class LegendaryItem : IItem
    {
        public string Name { get; set; }
        public int Quality { get;} = 80;

        public LegendaryItem(string name)
        {
            Name = name;
        }
    }
}
