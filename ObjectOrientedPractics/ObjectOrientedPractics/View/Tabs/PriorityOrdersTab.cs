using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;

namespace ObjectOrientedPractics.View.Tabs
{
    public partial class PriorityOrdersTab : UserControl
    {
        private PriorityOrder _priorityOrder;
        private List<Item> _items = new List<Item>();

        public List<Item> Items
        {
            get { return _items; }
            set { _items = value; }
        }

        public PriorityOrdersTab()
        {
            InitializeComponent();
            StatusComboBox.DataSource = Enum.GetValues(typeof(OrderStatus));
            DeliveryTimeComboBox.DataSource = Enum.GetValues(typeof(DeliveryTime));
            _priorityOrder = new PriorityOrder();
            UpdateUI();
        }

        private void UpdateUI()
        {
            IdTextBox.Text = _priorityOrder.Id.ToString();
            CreatedTextBox.Text = _priorityOrder.Date.ToString("g");
            StatusComboBox.SelectedItem = _priorityOrder.Status;
            DeliveryTimeComboBox.SelectedItem = _priorityOrder.DeliveryTime;
            OrderAddressControl.Address = _priorityOrder.Address;

            OrderItemsListBox.Items.Clear();
            foreach (var item in _priorityOrder.Items)
                OrderItemsListBox.Items.Add($"{item.Name} - {item.Cost}");

            AmountLabel.Text = _priorityOrder.Amount.ToString("F2");
        }

        private void AddItemButton_Click(object sender, EventArgs e)
        {
            if (_items == null || _items.Count == 0) return;
            Random rnd = new Random();
            _priorityOrder.Items.Add(_items[rnd.Next(_items.Count)]);
            UpdateUI();
        }

        private void RemoveItemButton_Click(object sender, EventArgs e)
        {
            int index = OrderItemsListBox.SelectedIndex;
            if (index == -1) return;

            _priorityOrder.Items.RemoveAt(index);

            // Логика выделения следующего элемента (по заданию)
            if (_priorityOrder.Items.Count > 0)
            {
                int newIndex = (index < _priorityOrder.Items.Count) ? index : _priorityOrder.Items.Count - 1;
                OrderItemsListBox.SelectedIndex = newIndex;
            }
            UpdateUI();
        }

        private void ClearOrderButton_Click(object sender, EventArgs e)
        {
            // Требование задания: пересоздать объект заказа
            _priorityOrder = new PriorityOrder();
            UpdateUI();
        }
    }
}