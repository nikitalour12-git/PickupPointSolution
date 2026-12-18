using System;
using System.Collections.Generic;
using System.Windows;
using System.Globalization;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Validation;

namespace PickupPointApp
{
    public partial class ProductEditWindow : Window
    {
        private readonly int _id;
        public Product Result { get; private set; }

        public ProductEditWindow(Product existing)
        {
            InitializeComponent();
            if (existing != null)
            {
                _id = existing.ProductId;
                Title = "Товар — изменение";
                NameBox.Text = existing.Name;
                ArticleBox.Text = existing.Article;
                PriceBox.Text = existing.Price.ToString("0.00", CultureInfo.CurrentCulture);
            }
            else
            {
                Title = "Товар — добавление";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            decimal price;
            if (!decimal.TryParse(PriceBox.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out price))
            {
                MessageBox.Show("Цена должна быть числом.", "Проверьте данные", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var entity = new Product { ProductId = _id, Name = NameBox.Text.Trim(), Article = ArticleBox.Text.Trim(), Price = price };
            var errors = EntityValidator.ValidateProduct(entity);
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
