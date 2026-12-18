using System;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Validation;
using Xunit;

namespace PickupPointApp.Tests
{
    public class EntityValidatorTests
    {
        [Theory]
        [InlineData("+79990001122", true)]
        [InlineData("89990001122", true)]
        [InlineData("123", false)]
        [InlineData("+7999abc1122", false)]
        [InlineData("", false)]
        [InlineData("   ", false)]
        [InlineData(null, false)]
        public void IsValidPhone(string phone, bool expected)
        {
            Assert.Equal(expected, EntityValidator.IsValidPhone(phone));
        }

        [Theory]
        [InlineData("a@b.ru", true)]
        [InlineData("a@b", false)]
        [InlineData("a b@c.ru", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void IsValidEmail(string email, bool expected)
        {
            Assert.Equal(expected, EntityValidator.IsValidEmail(email));
        }

        [Fact]
        public void Customer_Valid_NoErrors()
        {
            Assert.Empty(EntityValidator.ValidateCustomer(new Customer { FullName = "Иванов", Phone = "+79990001122", Email = "i@t.ru" }));
        }

        [Fact]
        public void Customer_Empty_ThreeErrors()
        {
            Assert.Equal(3, EntityValidator.ValidateCustomer(new Customer { FullName = " ", Phone = "1", Email = "x" }).Count);
        }

        [Fact]
        public void Product_Valid_NoErrors()
        {
            Assert.Empty(EntityValidator.ValidateProduct(new Product { Name = "Т", Article = "А", Price = 1m }));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void Product_Empty_AndNonPositivePrice_ThreeErrors(int price)
        {
            Assert.Equal(3, EntityValidator.ValidateProduct(new Product { Name = "", Article = null, Price = price }).Count);
        }

        [Fact]
        public void Employee_Valid_NoErrors()
        {
            Assert.Empty(EntityValidator.ValidateEmployee(new Employee { FullName = "А", Position = "Б", Phone = "+79990001122", PickupPointId = 1 }));
        }

        [Fact]
        public void Employee_Empty_FourErrors()
        {
            Assert.Equal(4, EntityValidator.ValidateEmployee(new Employee { FullName = "", Position = "", Phone = "", PickupPointId = 0 }).Count);
        }

        [Fact]
        public void PickupPoint_Valid_NoErrors()
        {
            Assert.Empty(EntityValidator.ValidatePickupPoint(new PickupPoint { Code = "1", City = "Г", Address = "А", WorkingHours = "Р", Phone = "+79990001122" }));
        }

        [Fact]
        public void PickupPoint_Empty_FiveErrors()
        {
            Assert.Equal(5, EntityValidator.ValidatePickupPoint(new PickupPoint { Code = "", City = "", Address = "", WorkingHours = "", Phone = "" }).Count);
        }

        private static Order ValidOrder()
        {
            return new Order { OrderNumber = "N-1", CustomerId = 1, PickupPointId = 1, CreatedAt = new DateTime(2026, 1, 10), Status = "Новый" };
        }

        [Fact]
        public void Order_Valid_NoErrors()
        {
            Assert.Empty(EntityValidator.ValidateOrder(ValidOrder()));
        }

        [Fact]
        public void Order_Empty_Errors()
        {
            var o = new Order { OrderNumber = "", CustomerId = 0, PickupPointId = 0, Status = "???" };
            Assert.Equal(5, EntityValidator.ValidateOrder(o).Count);
        }

        [Fact]
        public void Order_ArrivedBeforeCreated_Error()
        {
            var o = ValidOrder();
            o.ArrivedAt = o.CreatedAt.AddDays(-1);
            Assert.Single(EntityValidator.ValidateOrder(o));
        }

        [Fact]
        public void Order_IssuedBeforeCreated_Error()
        {
            var o = ValidOrder();
            o.IssuedAt = o.CreatedAt.AddDays(-1);
            Assert.Single(EntityValidator.ValidateOrder(o));
        }

        [Fact]
        public void Order_IssuedStatus_WithoutIssueData_Error()
        {
            var o = ValidOrder();
            o.Status = "Выдан";
            Assert.Single(EntityValidator.ValidateOrder(o));
        }

        [Fact]
        public void Order_IssuedStatus_WithoutEmployee_Error()
        {
            var o = ValidOrder();
            o.Status = "Выдан";
            o.IssuedAt = o.CreatedAt.AddDays(1);
            Assert.Single(EntityValidator.ValidateOrder(o));
        }

        [Fact]
        public void Order_IssuedStatus_Complete_NoErrors()
        {
            var o = ValidOrder();
            o.Status = "Выдан";
            o.ArrivedAt = o.CreatedAt.AddDays(1);
            o.IssuedAt = o.CreatedAt.AddDays(2);
            o.IssuedByEmployeeId = 1;
            Assert.Empty(EntityValidator.ValidateOrder(o));
        }

        [Fact]
        public void OrderItem_Valid_NoErrors()
        {
            Assert.Empty(EntityValidator.ValidateOrderItem(new OrderItem { OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 1m }));
        }

        [Fact]
        public void OrderItem_Invalid_FourErrors()
        {
            Assert.Equal(4, EntityValidator.ValidateOrderItem(new OrderItem { OrderId = 0, ProductId = 0, Quantity = 0, UnitPrice = 0m }).Count);
        }
    }
}
