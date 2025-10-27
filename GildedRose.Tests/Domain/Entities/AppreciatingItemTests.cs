using Microsoft.VisualStudio.TestTools.UnitTesting;
using GildedRose.Domain.Entities;

namespace GildedRose.Tests.Domain.Entities
{
    [TestClass]
    public class AppreciatingItemTests
    {
        [TestMethod]
        public void Age_WhenSellInPositive_IncreasesQualityByOne()
        {
            // Arrange
            var item = new AppreciatingItem("Aged Brie", 10, 5);

            // Act
            item.Age();

            // Assert
            Assert.AreEqual(11, item.Quality);
            Assert.AreEqual(4, item.SellIn);
        }

        [TestMethod]
        public void Age_WhenSellInNegative_IncreasesQualityByTwo()
        {
            // Arrange
            var item = new AppreciatingItem("Aged Brie", 10, 0);

            // Act
            item.Age();

            // Assert
            Assert.AreEqual(12, item.Quality);
            Assert.AreEqual(-1, item.SellIn);
        }

        [TestMethod]
        public void Age_WhenQualityWouldExceedFifty_ClampsToFifty()
        {
            // Arrange
            var item = new AppreciatingItem("Aged Brie", 49, 5);

            // Act
            item.Age();

            // Assert
            Assert.AreEqual(50, item.Quality);
        }

        [TestMethod]
        public void Age_MultipleDaysWithSellInTransition_CalculatesCorrectly()
        {
            // Arrange
            var item = new AppreciatingItem("Aged Brie", 10, 2);

            // Act
            for (int i = 0; i < 4; i++)
            {
                item.Age();
            }

            // Assert
            // Día 1: 10 + 1 = 11, sellIn = 1
            // Día 2: 11 + 1 = 12, sellIn = 0  
            // Día 3: 12 + 2 = 14, sellIn = -1
            // Día 4: 14 + 2 = 16, sellIn = -2
            Assert.AreEqual(16, item.Quality);
            Assert.AreEqual(-2, item.SellIn);
        }

        [TestMethod]
        public void Age_WhenStartingAtZeroQuality_IncreasesCorrectly()
        {
            // Arrange
            var item = new AppreciatingItem("Aged Brie", 0, 3);

            // Act
            item.Age();

            // Assert
            Assert.AreEqual(1, item.Quality);
        }
    }
}