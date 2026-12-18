using System;
using System.Windows;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Repositories;
using PickupPointApp.Core.Services;
using PickupPointApp.Core.Validation;

namespace PickupPointApp
{
    public partial class OrderItemsWindow : Window
    {
        private readonly int _orderId;
        private readonly OrderItemRepository _items;
        private readonly OrderRepository _orders;
        private readonly OrderService _service = new OrderService();

        public OrderItemsWindow(int orderId, string orderNumber, OrderItemRepository items, OrderRepository orders, ProductRepository products)
        {
            InitializeComponent();
            _orderId = orderId;
            _items = items;
            _orders = orders;
            HeaderText.Text = "Заказ " + orderNumber;
            try
            {
                ProductBox.ItemsSource = products.GetAll();
                Reload();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Reload()
        {
            var details = _orders.GetOrderDetails(_orderId);
            ItemsGrid.ItemsSource = details;
            TotalText.Text = "Итого: " + _service.CalculateTotal(details).ToString("N2") + " руб.";
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            var product = ProductBox.SelectedItem as Product;
            int quantity;
            if (product == null || !int.TryParse(QtyBox.Text.Trim(), out quantity))
            {
                MessageBox.Show("Выберите товар и укажите количество числом.", "Проверьте данные", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var item = new OrderItem { OrderId = _orderId, ProductId = product.ProductId, Quantity = quantity, UnitPrice = product.Price };
            var errors = EntityValidator.ValidateOrderItem(item);
            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join(Environment.NewLine, errors), "Проверьте данные", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                _items.Add(item);
                Reload();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteItem_Click(object sender, RoutedEventArgs e)
        {
            var detail = ItemsGrid.SelectedItem as OrderDetail;
            if (detail == null)
            {
                MessageBox.Show("Выберите позицию в таблице.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (MessageBox.Show("Удалить выбранную позицию?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            try
            {
                _items.Delete(detail.OrderItemId);
                Reload();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
