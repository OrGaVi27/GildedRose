using Microsoft.VisualStudio.TestTools.UnitTesting;
using GildedRose.Domain.Services;
using GildedRose.Domain.Entities;
using GildedRose.Domain.Contracts;

namespace GildedRose.Tests.Domain.Services
{
    [TestClass]
    public class ItemFactoryTests
    {
        [TestMethod]
        public void CreateItem_Type1_ReturnsCorrectName()
        {
            // Act
            var result = ItemFactory.CreateItem(1, "Test", 10, 5);

            // Assert
            Assert.IsInstanceOfType(result, typeof(DeppreciatingItem));
            Assert.AreEqual("Test", result.Name);
        }

        [TestMethod]
        public void CreateItem_Type3_ReturnsCorrectQuality()
        {
            // Act
            var result = ItemFactory.CreateItem(3, "Sulfuras");

            // Assert
            Assert.IsInstanceOfType(result, typeof(LegendaryItem));
            Assert.AreEqual(80, result.Quality);
        }

        [TestMethod]
        public void CreateItem_InvalidType_ThrowsArgumentException()
        {
            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() =>
                ItemFactory.CreateItem(99, "Invalid"));
        }

        [TestMethod]
        public void CreateItem_AllValidTypes_CreateCorrectInstances()
        {
            // Arrange
            var testCases = new[]
            {
                (type: 1, expectedType: typeof(DeppreciatingItem)),
                (type: 2, expectedType: typeof(AppreciatingItem)),
                (type: 3, expectedType: typeof(LegendaryItem)),
                (type: 4, expectedType: typeof(BackStagePass)),
                (type: 5, expectedType: typeof(ConjuredItem))
            };

            foreach (var (type, expectedType) in testCases)
            {
                // Act
                var result = ItemFactory.CreateItem(type, $"Item{type}");

                // Assert
                Assert.IsInstanceOfType(result, expectedType,
                    $"Type {type} should create {expectedType.Name}");
            }
        }
    }
}