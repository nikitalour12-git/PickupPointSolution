using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PickupPointApp.Core.Data;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Repositories;
using PickupPointApp.Core.Services;

namespace PickupPointApp
{
    public partial class MainWindow : Window
    {
        private readonly PickupPointRepository _points;
        private readonly EmployeeRepository _employees;
        private readonly CustomerRepository _customers;
        private readonly ProductRepository _products;
        private readonly OrderRepository _orders;
        private readonly OrderItemRepository _items;

        private string _section = "Orders";
        private bool _updating;

        public MainWindow()
        {
            InitializeComponent();

            var factory = new DbConnectionFactory(App.ConnectionString);
            _points = new PickupPointRepository(factory);
            _employees = new EmployeeRepository(factory);
            _customers = new CustomerRepository(factory);
            _products = new ProductRepository(factory);
            _orders = new OrderRepository(factory);
            _items = new OrderItemRepository(factory);

            _updating = true;
            StatusFilter.ItemsSource = new[] { "Все" }.Concat(OrderService.Statuses).ToList();
            StatusFilter.SelectedIndex = 0;
            _updating = false;

            Loaded += (s, e) => LoadSection();
        }

        // ---------- Навигация и загрузка ----------

        private void Nav_Click(object sender, RoutedEventArgs e)
        {
            _section = (string)((Button)sender).Tag;
            _updating = true;
            SearchBox.Text = string.Empty;
            StatusFilter.SelectedIndex = 0;
            _updating = false;
            LoadSection();
        }

        private void LoadSection()
        {
            try
            {
                bool isOrders = _section == "Orders";
                OrdersPanel.Visibility = isOrders ? Visibility.Visible : Visibility.Collapsed;
                ItemsButton.Visibility = isOrders ? Visibility.Visible : Visibility.Collapsed;
                ReportButton.Visibility = isOrders ? Visibility.Visible : Visibility.Collapsed;

                switch (_section)
                {
                    case "Orders": TitleText.Text = "Заказы"; ApplyOrderFilter(); break;
                    case "Customers": TitleText.Text = "Клиенты"; SetItems(_customers.GetAll()); break;
                    case "Products": TitleText.Text = "Товары"; SetItems(_products.GetAll()); break;
                    case "Employees": TitleText.Text = "Сотрудники"; SetItems(_employees.GetAll()); break;
                    case "Points": TitleText.Text = "ПВЗ"; SetItems(_points.GetAll()); break;
                }
                StatusText.Text = "Готово";
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void SetItems<T>(IList<T> items)
        {
            MainGrid.ItemsSource = items;
            CountText.Text = "Записей: " + items.Count;
        }

        private void ShowError(Exception ex)
        {
            StatusText.Text = "Ошибка: " + ex.Message;
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void Run(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // ---------- Фильтр и поиск заказов ----------

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (!IsLoaded || _updating || _section != "Orders") return;
            Run(() =>
            {
                ApplyOrderFilter();
                StatusText.Text = "Готово";
            });
        }

        private void ApplyOrderFilter()
        {
            string status = StatusFilter.SelectedItem as string;
            bool hasStatus = status != null && status != "Все";
            string query = SearchBox.Text.Trim();

            List<Order> list;
            if (query.Length > 0)
            {
                list = _orders.Search(query);
                if (hasStatus) list = list.Where(o => o.Status == status).ToList();
            }
            else if (hasStatus)
            {
                list = _orders.GetByStatus(status);
            }
            else
            {
                list = _orders.GetAll();
            }
            SetItems(list);
        }

        // ---------- Добавить / Изменить / Удалить / Обновить ----------

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            Run(() =>
            {
                switch (_section)
                {
                    case "Orders":
                        {
                            var w = new OrderEditWindow(null, _customers.GetAll(), _points.GetAll(), _employees.GetAll()) { Owner = this };
                            if (w.ShowDialog() == true) _orders.Add(w.Result);
                            break;
                        }
                    case "Customers":
                        {
                            var w = new CustomerEditWindow(null) { Owner = this };
                            if (w.ShowDialog() == true) _customers.Add(w.Result);
                            break;
                        }
                    case "Products":
                        {
                            var w = new ProductEditWindow(null) { Owner = this };
                            if (w.ShowDialog() == true) _products.Add(w.Result);
                            break;
                        }
                    case "Employees":
                        {
                            var w = new EmployeeEditWindow(null, _points.GetAll()) { Owner = this };
                            if (w.ShowDialog() == true) _employees.Add(w.Result);
                            break;
                        }
                    case "Points":
                        {
                            var w = new PickupPointEditWindow(null) { Owner = this };
                            if (w.ShowDialog() == true) _points.Add(w.Result);
                            break;
                        }
                }
                LoadSection();
            });
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            object selected = MainGrid.SelectedItem;
            if (selected == null)
            {
                MessageBox.Show("Выберите запись в таблице.", "Изменение", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            Run(() =>
            {
                switch (_section)
                {
                    case "Orders":
                        {
                            var w = new OrderEditWindow((Order)selected, _customers.GetAll(), _points.GetAll(), _employees.GetAll()) { Owner = this };
                            if (w.ShowDialog() == true) _orders.Update(w.Result);
                            break;
                        }
                    case "Customers":
                        {
                            var w = new CustomerEditWindow((Customer)selected) { Owner = this };
                            if (w.ShowDialog() == true) _customers.Update(w.Result);
                            break;
                        }
                    case "Products":
                        {
                            var w = new ProductEditWindow((Product)selected) { Owner = this };
                            if (w.ShowDialog() == true) _products.Update(w.Result);
                            break;
                        }
                    case "Employees":
                        {
                            var w = new EmployeeEditWindow((Employee)selected, _points.GetAll()) { Owner = this };
                            if (w.ShowDialog() == true) _employees.Update(w.Result);
                            break;
                        }
                    case "Points":
                        {
                            var w = new PickupPointEditWindow((PickupPoint)selected) { Owner = this };
                            if (w.ShowDialog() == true) _points.Update(w.Result);
                            break;
                        }
                }
                LoadSection();
            });
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            object selected = MainGrid.SelectedItem;
            if (selected == null)
            {
                MessageBox.Show("Выберите запись в таблице.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var answer = MessageBox.Show("Удалить выбранную запись?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer != MessageBoxResult.Yes) return;

            Run(() =>
            {
                switch (_section)
                {
                    case "Orders": _orders.Delete(((Order)selected).OrderId); break;
                    case "Customers": _customers.Delete(((Customer)selected).CustomerId); break;
                    case "Products": _products.Delete(((Product)selected).ProductId); break;
                    case "Employees": _employees.Delete(((Employee)selected).EmployeeId); break;
                    case "Points": _points.Delete(((PickupPoint)selected).PickupPointId); break;
                }
                LoadSection();
            });
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadSection();
        }

        // ---------- Позиции заказа и отчёт ----------

        private void Items_Click(object sender, RoutedEventArgs e)
        {
            var order = MainGrid.SelectedItem as Order;
            if (order == null)
            {
                MessageBox.Show("Выберите заказ в таблице.", "Позиции заказа", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            Run(() => new OrderItemsWindow(order.OrderId, order.OrderNumber, _items, _orders, _products) { Owner = this }.ShowDialog());
        }

        private void Report_Click(object sender, RoutedEventArgs e)
        {
            Run(() => new ReportWindow(_orders) { Owner = this }.ShowDialog());
        }
    }
}
