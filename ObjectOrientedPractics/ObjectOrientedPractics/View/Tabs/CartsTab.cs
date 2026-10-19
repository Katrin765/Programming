using System;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;

namespace ObjectOrientedPractics.View.Tabs
{
    public partial class CartsTab : UserControl
    {
        private List<Item> _items = new List<Item>();
        private List<Customer> _customers = new List<Customer>();
        private Customer _currentCustomer = null;

        public List<Item> Items
        {
            get { return _items; }
            set { _items = value; RefreshData(); }
        }

        public List<Customer> Customers
        {
            get { return _customers; }
            set { _customers = value; RefreshData(); }
        }

        public CartsTab()
        {
            InitializeComponent();

            CustomersComboBox.SelectedIndexChanged += CustomersComboBox_SelectedIndexChanged;
            AddToCartButton.Click += AddToCartButton_Click;
            RemoveItemButton.Click += RemoveItemButton_Click;
            ClearCartButton.Click += ClearCartButton_Click;
            CreateOrderButton.Click += CreateOrderButton_Click;
        }

        /// <summary>
        /// Обновляет данные на вкладке (товары и покупателей).
        /// </summary>
        public void RefreshData()
        {
            ItemsListBox.Items.Clear();
            CustomersComboBox.Items.Clear();

            if (_items != null)
            {
                foreach (var item in _items)
                    ItemsListBox.Items.Add($"{item.Name} - {item.Cost} руб.");
            }

            if (_customers != null)
            {
                foreach (var customer in _customers)
                    CustomersComboBox.Items.Add(customer.Fullname);
            }

            CustomersComboBox.SelectedIndex = -1;
            CartListBox.Items.Clear();
            AmountLabel.Text = "0,00";
            _currentCustomer = null;
        }

        private void CustomersComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CustomersComboBox.SelectedIndex == -1) return;
            _currentCustomer = _customers[CustomersComboBox.SelectedIndex];
            UpdateCartDisplay();
        }

        private void AddToCartButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null || ItemsListBox.SelectedIndex == -1) return;

            Item selectedItem = _items[ItemsListBox.SelectedIndex];
            _currentCustomer.Cart.Items.Add(selectedItem);
            UpdateCartDisplay();
        }

        private void RemoveItemButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null || CartListBox.SelectedIndex == -1) return;

            _currentCustomer.Cart.Items.RemoveAt(CartListBox.SelectedIndex);
            UpdateCartDisplay();
        }

        private void ClearCartButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null) return;

            _currentCustomer.Cart.Items.Clear();
            UpdateCartDisplay();
        }

        private void CreateOrderButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null || _currentCustomer.Cart.Items.Count == 0)
            {
                MessageBox.Show("Корзина пуста!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Создаём заказ и инициализируем данные
            Order newOrder = new Order();
            newOrder.Address = _currentCustomer.Address;

            // Переносим товары из корзины в заказ
            newOrder.Items.AddRange(_currentCustomer.Cart.Items);

            // Добавляем заказ покупателю и очищаем корзину
            _currentCustomer.Orders.Add(newOrder);
            _currentCustomer.Cart.Items.Clear();

            UpdateCartDisplay();
            MessageBox.Show("Заказ успешно создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Обновляет отображение товаров в корзине и общей суммы.
        /// </summary>
        private void UpdateCartDisplay()
        {
            CartListBox.Items.Clear();
            if (_currentCustomer != null)
            {
                foreach (var item in _currentCustomer.Cart.Items)
                    CartListBox.Items.Add($"{item.Name} - {item.Cost} руб.");

                AmountLabel.Text = _currentCustomer.Cart.Amount.ToString("F2");
            }
            else
            {
                AmountLabel.Text = "0,00";
            }
        }
    }
}