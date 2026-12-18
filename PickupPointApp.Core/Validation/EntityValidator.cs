using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Services;

namespace PickupPointApp.Core.Validation
{
    /// <summary>Валидаторы сущностей. Каждый метод возвращает список ошибок (пустой — данные корректны).</summary>
    public static class EntityValidator
    {
        private static readonly Regex PhoneRegex = new Regex(@"^\+?\d{10,15}$");
        private static readonly Regex EmailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private static readonly OrderService OrderSvc = new OrderService();

        public static bool IsValidPhone(string phone)
        {
            return !string.IsNullOrWhiteSpace(phone) && PhoneRegex.IsMatch(phone);
        }

        public static bool IsValidEmail(string email)
        {
            return !string.IsNullOrWhiteSpace(email) && EmailRegex.IsMatch(email);
        }

        public static List<string> ValidateCustomer(Customer c)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(c.FullName)) errors.Add("Укажите ФИО клиента.");
            if (!IsValidPhone(c.Phone)) errors.Add("Телефон должен содержать 10–15 цифр (допустим «+» в начале).");
            if (!IsValidEmail(c.Email)) errors.Add("Укажите корректный email.");
            return errors;
        }

        public static List<string> ValidateProduct(Product p)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(p.Name)) errors.Add("Укажите наименование товара.");
            if (string.IsNullOrWhiteSpace(p.Article)) errors.Add("Укажите артикул товара.");
            if (p.Price <= 0) errors.Add("Цена должна быть больше нуля.");
            return errors;
        }

        public static List<string> ValidateEmployee(Employee e)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(e.FullName)) errors.Add("Укажите ФИО сотрудника.");
            if (string.IsNullOrWhiteSpace(e.Position)) errors.Add("Укажите должность.");
            if (!IsValidPhone(e.Phone)) errors.Add("Телефон должен содержать 10–15 цифр (допустим «+» в начале).");
            if (e.PickupPointId <= 0) errors.Add("Выберите ПВЗ.");
            return errors;
        }

        public static List<string> ValidatePickupPoint(PickupPoint p)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(p.Code)) errors.Add("Укажите код ПВЗ.");
            if (string.IsNullOrWhiteSpace(p.City)) errors.Add("Укажите город.");
            if (string.IsNullOrWhiteSpace(p.Address)) errors.Add("Укажите адрес.");
            if (string.IsNullOrWhiteSpace(p.WorkingHours)) errors.Add("Укажите режим работы.");
            if (!IsValidPhone(p.Phone)) errors.Add("Телефон должен содержать 10–15 цифр (допустим «+» в начале).");
            return errors;
        }

        public static List<string> ValidateOrder(Order o)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(o.OrderNumber)) errors.Add("Укажите номер заказа.");
            if (o.CustomerId <= 0) errors.Add("Выберите клиента.");
            if (o.PickupPointId <= 0) errors.Add("Выберите ПВЗ.");
            if (!OrderSvc.IsValidStatus(o.Status)) errors.Add("Недопустимый статус заказа.");
            if (o.CreatedAt == default(DateTime)) errors.Add("Укажите дату оформления.");
            else
            {
                if (o.ArrivedAt.HasValue && o.ArrivedAt.Value < o.CreatedAt) errors.Add("Дата поступления не может быть раньше даты оформления.");
                if (o.IssuedAt.HasValue && o.IssuedAt.Value < o.CreatedAt) errors.Add("Дата выдачи не может быть раньше даты оформления.");
            }
            if (o.Status == "Выдан" && (!o.IssuedAt.HasValue || !o.IssuedByEmployeeId.HasValue))
                errors.Add("Для статуса «Выдан» укажите дату выдачи и сотрудника.");
            return errors;
        }

        public static List<string> ValidateOrderItem(OrderItem i)
        {
            var errors = new List<string>();
            if (i.OrderId <= 0) errors.Add("Не указан заказ.");
            if (i.ProductId <= 0) errors.Add("Выберите товар.");
            if (i.Quantity <= 0) errors.Add("Количество должно быть больше нуля.");
            if (i.UnitPrice <= 0) errors.Add("Цена должна быть больше нуля.");
            return errors;
        }
    }
}
