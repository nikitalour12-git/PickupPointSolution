using System;
using System.Collections.Generic;
using System.Windows;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Validation;

namespace PickupPointApp
{
    public partial class CustomerEditWindow : Window
    {
        private readonly int _id;
        public Customer Result { get; private set; }

        public CustomerEditWindow(Customer existing)
        {
            InitializeComponent();
            if (existing != null)
            {
                _id = existing.CustomerId;
                Title = "Клиент — изменение";
                FullNameBox.Text = existing.FullName;
                PhoneBox.Text = existing.Phone;
                EmailBox.Text = existing.Email;
            }
            else
            {
                Title = "Клиент — добавление";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var entity = new Customer { CustomerId = _id, FullName = FullNameBox.Text.Trim(), Phone = PhoneBox.Text.Trim(), Email = EmailBox.Text.Trim() };
            var errors = EntityValidator.ValidateCustomer(entity);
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
