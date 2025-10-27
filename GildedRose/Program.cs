using GildedRose.Domain.Contracts;
using GildedRose.Domain.Services;
using GildedRose.Application.Services;

internal class Program
{
    private static void Main(string[] args)
    {
        int daysToSimulate= 2; // Number of days to simulate

        List<IItem> items = new List<IItem>
        {
            ItemFactory.CreateItem(1, "+5 Dexterity Vest", 20, 10),
            ItemFactory.CreateItem(2, "Aged Brie", 0, 2),
            ItemFactory.CreateItem(3, "Sulfuras, Hand of Ragnaros"),
            ItemFactory.CreateItem(4, "Backstage passes to a TAFKAL80ETC concert", 20, 15),
            ItemFactory.CreateItem(5, "Conjured Mana Cake", 6, 3)
        };

        ItemServices itemServices = new ItemServices();

        for (int day = 0; day < daysToSimulate; day++)
        {
            itemServices.UpdateQuality(items);
        }

        foreach (IItem item in items)
        {
            Console.WriteLine($"{item.Name}\n" +
                              $" |> Quality: {item.Quality}\n");
        }
    }
}