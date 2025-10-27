using Microsoft.VisualStudio.TestTools.UnitTesting;
using GildedRose.Domain.Entities;

namespace GildedRose.Tests.Domain.Entities
{
    [TestClass]
    public class BackStagePassTests
    {
        [TestMethod]
        public void Age_WhenSellInGreaterThan10_QualityDoesNotIncrease()
        {
            // Arrange
            var item = new BackStagePass("Backstage Pass", 10, 15);

            // Act
            item.Age();

            // Assert
            Assert.AreEqual(10, item.Quality);
        }

        [TestMethod]
        public void Age_WhenSellInBetween6And10_IncreasesQualityByTwo()
        {
            // Arrange
            var item = new BackStagePass("Backstage Pass", 10, 10);

            // Act
            item.Age();

            // Assert
            Assert.AreEqual(12, item.Quality);
        }

        [TestMethod]
        public void Age_WhenSellInBetween1And5_IncreasesQualityByThree()
        {
            // Arrange
            var item = new BackStagePass("Backstage Pass", 10, 5);

            // Act
            item.Age();

            // Assert
            Assert.AreEqual(13, item.Quality);
        }

        [TestMethod]
        public void Age_WhenSellInZeroOrNegative_QualityDropsToZero()
        {
            // Arrange
            var item = new BackStagePass("Backstage Pass", 10, 0);

            // Act
            item.Age();

            // Assert
            Assert.AreEqual(0, item.Quality);
        }

        [TestMethod]
        public void Age_WhenQualityNearMax_DoesNotExceed50()
        {
            // Arrange
            var item = new BackStagePass("Backstage Pass", 49, 5);

            // Act
            item.Age();

            // Assert
            Assert.AreEqual(50, item.Quality);
        }
    }
}