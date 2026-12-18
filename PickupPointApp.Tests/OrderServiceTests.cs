using System.Collections.Generic;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Services;
using Xunit;

namespace PickupPointApp.Tests
{
    public class OrderServiceTests
    {
        [Theory]
        [InlineData("Новый", true)]
        [InlineData("В пути", true)]
        [InlineData("В ПВЗ", true)]
        [InlineData("Выдан", true)]
        [InlineData("Возврат", true)]
        [InlineData("Неизвестно", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void IsValidStatus_Returns_Expected(string status, bool expected)
        {
            var service = new OrderService();
            Assert.Equal(expected, service.IsValidStatus(status));
        }

        [Fact]
        public void CalculateTotal_SumsItems()
        {
            var items = new List<OrderDetail>
            {
                new OrderDetail { Quantity = 2, UnitPrice = 100m },
                new OrderDetail { Quantity = 1, UnitPrice = 50.5m }
            };
            Assert.Equal(250.5m, new OrderService().CalculateTotal(items));
        }

        [Fact]
        public void CalculateTotal_EmptyList_IsZero()
        {
            Assert.Equal(0m, new OrderService().CalculateTotal(new List<OrderDetail>()));
        }
    }
}
