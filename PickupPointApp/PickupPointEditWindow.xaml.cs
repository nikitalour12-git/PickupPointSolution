using System;
using System.Collections.Generic;
using System.Windows;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Validation;

namespace PickupPointApp
{
    public partial class PickupPointEditWindow : Window
    {
        private readonly int _id;
        public PickupPoint Result { get; private set; }

        public PickupPointEditWindow(PickupPoint existing)
        {
            InitializeComponent();
            if (existing != null)
            {
                _id = existing.PickupPointId;
                Title = "ПВЗ — изменение";
                CodeBox.Text = existing.Code;
                CityBox.Text = existing.City;
                AddressBox.Text = existing.Address;
                HoursBox.Text = existing.WorkingHours;
                PhoneBox.Text = existing.Phone;
            }
            else
            {
                Title = "ПВЗ — добавление";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var entity = new PickupPoint { PickupPointId = _id, Code = CodeBox.Text.Trim(), City = CityBox.Text.Trim(), Address = AddressBox.Text.Trim(), WorkingHours = HoursBox.Text.Trim(), Phone = PhoneBox.Text.Trim() };
            var errors = EntityValidator.ValidatePickupPoint(entity);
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
