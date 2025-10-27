using GildedRose.Domain.Contracts;

namespace GildedRose.Application.Services
{
    public class ItemServices
    {
        public void UpdateQuality(List<IItem> itemList)
        {
            foreach (var item in itemList.OfType<IVariableQuality>())
            {
                item.Age();
            }
        }
    }
}
