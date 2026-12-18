using System;
using System.Collections.Generic;
using System.Windows;
using PickupPointApp.Core.Services;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Validation;

namespace PickupPointApp
{
    public partial class OrderEditWindow : Window
    {
        private readonly int _id;
        public Order Result { get; private set; }

        public OrderEditWindow(Order existing, IList<Customer> customers, IList<PickupPoint> points, IList<Employee> employees)
        {
            InitializeComponent();
            var employeeList = new List<Employee> { new Employee { EmployeeId = 0, FullName = "— не выбран —" } };
            employeeList.AddRange(employees);
            CustomerBox.ItemsSource = customers;
            PointBox.ItemsSource = points;
            EmployeeBox.ItemsSource = employeeList;
            StatusBox.ItemsSource = OrderService.Statuses;
            StatusBox.SelectedIndex = 0;
            EmployeeBox.SelectedIndex = 0;
            CreatedPicker.SelectedDate = DateTime.Today;
            if (existing != null)
            {
                _id = existing.OrderId;
                Title = "Заказ — изменение";
                NumberBox.Text = existing.OrderNumber;
                CustomerBox.SelectedValue = existing.CustomerId;
                PointBox.SelectedValue = existing.PickupPointId;
                StatusBox.SelectedItem = existing.Status;
                CreatedPicker.SelectedDate = existing.CreatedAt;
                ArrivedPicker.SelectedDate = existing.ArrivedAt;
                IssuedPicker.SelectedDate = existing.IssuedAt;
                EmployeeBox.SelectedValue = existing.IssuedByEmployeeId ?? 0;
            }
            else
            {
                Title = "Заказ — добавление";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            int employeeId = EmployeeBox.SelectedValue == null ? 0 : (int)EmployeeBox.SelectedValue;
            var entity = new Order
            {
                OrderId = _id,
                OrderNumber = NumberBox.Text.Trim(),
                CustomerId = CustomerBox.SelectedValue == null ? 0 : (int)CustomerBox.SelectedValue,
                PickupPointId = PointBox.SelectedValue == null ? 0 : (int)PointBox.SelectedValue,
                Status = StatusBox.SelectedItem as string,
                CreatedAt = CreatedPicker.SelectedDate ?? default(DateTime),
                ArrivedAt = ArrivedPicker.SelectedDate,
                IssuedAt = IssuedPicker.SelectedDate,
                IssuedByEmployeeId = employeeId == 0 ? (int?)null : employeeId
            };
            var errors = EntityValidator.ValidateOrder(entity);
            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join(Environment.NewLine, errors), "Проверьте данные", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            Result = entity;
            DialogResult = true;
        }
    }
}
