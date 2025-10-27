using Microsoft.VisualStudio.TestTools.UnitTesting;
using GildedRose.Domain.Entities;

namespace GildedRose.Tests.Domain.Entities
{
    [TestClass]
    public class ConjuredItemTests
    {
        [TestMethod]
        public void Age_WhenSellInPositive_DecreasesQualityByTwo()
        {
            // Arrange
            var item = new ConjuredItem("Conjured Mana Cake", 10, 5);

            // Act 
            item.Age();

            // Assert
            Assert.AreEqual(8, item.Quality);
            Assert.AreEqual(4, item.SellIn);
        }

        [TestMethod]
        public void Age_WhenSellInNegative_DecreasesQualityByFour()
        {
            // Arrange
            var item = new ConjuredItem("Conjured Mana Cake", 10, 0);

            // Act
            item.Age();

            // Assert
            Assert.AreEqual(6, item.Quality);
            Assert.AreEqual(-1, item.SellIn);
        }

        [TestMethod]
        public void Age_WhenQualityIsZero_QualityRemainsZero()
        {
            // Arrange
            var item = new ConjuredItem("Conjured Mana Cake", 0, 5);

            // Act
            item.Age();

            // Assert
            Assert.AreEqual(0, item.Quality);
        }

        [TestMethod]
        public void Age_WhenQualityWouldBecomeNegative_ClampsToZero()
        {
            // Arrange
            var item = new ConjuredItem("Conjured Mana Cake", 1, -1);

            // Act
            item.Age();

            // Assert
            Assert.AreEqual(0, item.Quality);
        }

        [TestMethod]
        public void Age_MultipleDays_CalculatesCorrectly()
        {
            // Arrange
            var item = new ConjuredItem("Conjured Mana Cake", 10, 2);

            // Act
            for (int i = 0; i < 3; i++)
            {
                item.Age();
            }

            // Assert
            // Día 1: 10 - 2 = 8, sellIn = 1
            // Día 2: 8 - 2 = 6, sellIn = 0  
            // Día 3: 6 - 4 = 2, sellIn = -1
            Assert.AreEqual(2, item.Quality);
            Assert.AreEqual(-1, item.SellIn);
        }
    }
}