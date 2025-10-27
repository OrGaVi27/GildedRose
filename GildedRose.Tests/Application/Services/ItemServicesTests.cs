using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using GildedRose.Application.Services;
using GildedRose.Domain.Contracts;
using System.Collections.Generic;

namespace GildedRose.Tests.Application.Services
{
    [TestClass]
    public class ItemServicesTests
    {
        [TestMethod]
        public void UpdateQuality_WhenMixedItems_CallsAgeOnlyOnVariableQualityItems()
        {
            // Arrange
            var variableQualityItem1 = Substitute.For<IItem, IVariableQuality>();
            var variableQualityItem2 = Substitute.For<IItem, IVariableQuality>();
            var regularItem = Substitute.For<IItem>();

            var items = new List<IItem>
            {
                variableQualityItem1,
                regularItem,
                variableQualityItem2
            };

            var service = new ItemServices();

            // Act
            service.UpdateQuality(items);

            // Assert
            ((IVariableQuality)variableQualityItem1).Received(1).Age();
            ((IVariableQuality)variableQualityItem2).Received(1).Age();
        }
    }
}