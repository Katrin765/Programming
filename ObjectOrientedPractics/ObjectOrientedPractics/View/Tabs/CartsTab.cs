using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Orders;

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

            // Привязка событий
            CustomersComboBox.SelectedIndexChanged += CustomersComboBox_SelectedIndexChanged;
            AddToCartButton.Click += AddToCartButton_Click;
            RemoveItemButton.Click += RemoveItemButton_Click;
            ClearCartButton.Click += ClearCartButton_Click;
            CreateOrderButton.Click += CreateOrderButton_Click;
            DiscountsCheckedListBox.ItemCheck += DiscountsCheckedListBox_ItemCheck;
        }

        public void RefreshData()
        {
            CustomersComboBox.Items.Clear();
            ItemsListBox.Items.Clear();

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
            ClearUI();
        }

        private void CustomersComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CustomersComboBox.SelectedIndex == -1)
            {
                _currentCustomer = null;
                ClearUI();
                return;
            }

            _currentCustomer = _customers[CustomersComboBox.SelectedIndex];

            // 1. СНАЧАЛА загружаем скидки. Теперь они появятся сразу, даже если корзина пуста.
            UpdateDiscounts();

            // 2. ЗАТЕМ обновляем корзину
            UpdateCartDisplay();
        }

        /// <summary>
        /// Обновляет и заполняет CheckedListBox скидками текущего покупателя.
        /// </summary>
        private void UpdateDiscounts()
        {
            DiscountsCheckedListBox.Items.Clear();

            if (_currentCustomer == null || _currentCustomer.Discounts == null)
            {
                UpdateTotals();
                return;
            }

            // Перебираем все скидки (накопительную и процентные)
            foreach (var discount in _currentCustomer.Discounts)
            {
                // Добавляем текст скидки и ставим галочку по умолчанию
                DiscountsCheckedListBox.Items.Add(discount.Info, true);
            }

            // Пересчитываем суммы (даже если корзина пуста, будет 0,00)
            UpdateTotals();
        }

        private void AddToCartButton_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null)
            {
                MessageBox.Show("Сначала выберите покупателя!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ItemsListBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите товар в списке слева!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Item selectedItem = _items[ItemsListBox.SelectedIndex];
            _currentCustomer.Cart.Items.Add(selectedItem);

            // Обновляем только корзину и суммы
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
            if (_currentCustomer == null || _currentCustomer.Cart.Items.Count == 0) return;

            Order newOrder = _currentCustomer.IsPriority ? new PriorityOrder() : new Order();
            newOrder.Address = _currentCustomer.Address;
            newOrder.Items.AddRange(_currentCustomer.Cart.Items);

            double totalDiscount = 0;
            for (int i = 0; i < DiscountsCheckedListBox.Items.Count; i++)
            {
                if (DiscountsCheckedListBox.GetItemChecked(i))
                {
                    totalDiscount += _currentCustomer.Discounts[i].Apply(_currentCustomer.Cart.Items);
                }
            }

            newOrder.DiscountAmount = totalDiscount;

            foreach (var discount in _currentCustomer.Discounts)
            {
                discount.Update(_currentCustomer.Cart.Items);
            }

            _currentCustomer.Orders.Add(newOrder);
            _currentCustomer.Cart.Items.Clear();

            UpdateCartDisplay();
            UpdateDiscounts(); // Обновляем текст скидок (баллы то изменились)

            MessageBox.Show("Заказ успешно создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateCartDisplay()
        {
            CartListBox.Items.Clear();

            if (_currentCustomer != null)
            {
                foreach (var item in _currentCustomer.Cart.Items)
                {
                    CartListBox.Items.Add($"{item.Name} - {item.Cost} руб.");
                }
                AmountLabel.Text = _currentCustomer.Cart.Amount.ToString("F2");
            }
            else
            {
                AmountLabel.Text = "0,00";
            }

            // Пересчитываем итоговую сумму (с учетом скидок)
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            if (_currentCustomer == null || _currentCustomer.Cart == null)
            {
                DiscountAmountLabel.Text = "0,00";
                TotalLabel.Text = "0,00";
                return;
            }

            double cartAmount = _currentCustomer.Cart.Amount;
            double totalDiscount = 0;

            for (int i = 0; i < DiscountsCheckedListBox.Items.Count; i++)
            {
                if (DiscountsCheckedListBox.GetItemChecked(i))
                {
                    // Полиморфизм: если товаров нет, Calculate вернет 0, но скидка не упадет
                    totalDiscount += _currentCustomer.Discounts[i].Calculate(_currentCustomer.Cart.Items);
                }
            }

            DiscountAmountLabel.Text = totalDiscount.ToString("F2");
            TotalLabel.Text = (cartAmount - totalDiscount).ToString("F2");
        }

        private void DiscountsCheckedListBox_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            this.BeginInvoke((MethodInvoker)delegate
            {
                UpdateTotals();
            });
        }

        private void ClearUI()
        {
            CartListBox.Items.Clear();
            DiscountsCheckedListBox.Items.Clear();
            AmountLabel.Text = "0,00";
            DiscountAmountLabel.Text = "0,00";
            TotalLabel.Text = "0,00";
        }
    }
}