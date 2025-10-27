using Microsoft.VisualStudio.TestTools.UnitTesting;
using GildedRose.Domain.Entities;

namespace GildedRose.Tests.Domain.Entities
{
    [TestClass]
    public class DepreciatingItemTests
    {
        [TestMethod]
        public void Age_WhenSellInPositive_DecreasesQualityByOne()
        {
            // Arrange
            var item = new DeppreciatingItem("Test Item", 10, 5);

            // Act
            item.Age();

            // Assert
            Assert.AreEqual(9, item.Quality);
            Assert.AreEqual(4, item.SellIn);
        }

        [TestMethod]
        public void Age_WhenSellInNegative_DecreasesQualityByTwo()
        {
            // Arrange
            var item = new DeppreciatingItem("Test Item", 10, 0);

            // Act
            item.Age();

            // Assert
            Assert.AreEqual(8, item.Quality);
            Assert.AreEqual(-1, item.SellIn);
        }

        [TestMethod]
        public void Age_WhenQualityWouldGoNegative_ClampsToZero()
        {
            // Arrange
            var item = new DeppreciatingItem("Test Item", 1, -1);

            // Act
            item.Age();

            // Assert
            Assert.AreEqual(0, item.Quality);
        }
    }
}