using System;
using System.Windows;
using PickupPointApp.Core.Repositories;

namespace PickupPointApp
{
    public partial class ReportWindow : Window
    {
        private readonly OrderRepository _orders;

        public ReportWindow(OrderRepository orders)
        {
            InitializeComponent();
            _orders = orders;
            DateTime today = DateTime.Today;
            FromPicker.SelectedDate = new DateTime(today.Year, today.Month, 1);
            ToPicker.SelectedDate = today;
        }

        private void Build_Click(object sender, RoutedEventArgs e)
        {
            DateTime? from = FromPicker.SelectedDate;
            DateTime? to = ToPicker.SelectedDate;
            if (!from.HasValue || !to.HasValue || from.Value > to.Value)
            {
                MessageBox.Show("Укажите корректный период.", "Проверьте данные", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                ReportGrid.ItemsSource = _orders.GetIssuedReport(from.Value, to.Value.AddDays(1));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
