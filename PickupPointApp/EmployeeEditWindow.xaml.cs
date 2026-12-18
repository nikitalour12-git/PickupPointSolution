using System;
using System.Collections.Generic;
using System.Windows;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Validation;

namespace PickupPointApp
{
    public partial class EmployeeEditWindow : Window
    {
        private readonly int _id;
        public Employee Result { get; private set; }

        public EmployeeEditWindow(Employee existing, IList<PickupPoint> points)
        {
            InitializeComponent();
            PointBox.ItemsSource = points;
            if (existing != null)
            {
                _id = existing.EmployeeId;
                Title = "Сотрудник — изменение";
                FullNameBox.Text = existing.FullName;
                PositionBox.Text = existing.Position;
                PhoneBox.Text = existing.Phone;
                PointBox.SelectedValue = existing.PickupPointId;
            }
            else
            {
                Title = "Сотрудник — добавление";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var entity = new Employee { EmployeeId = _id, FullName = FullNameBox.Text.Trim(), Position = PositionBox.Text.Trim(), Phone = PhoneBox.Text.Trim(), PickupPointId = PointBox.SelectedValue == null ? 0 : (int)PointBox.SelectedValue };
            var errors = EntityValidator.ValidateEmployee(entity);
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
