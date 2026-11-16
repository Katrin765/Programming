using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Пользовательский элемент управления для отображения всех заказов.
    /// </summary>
    public partial class OrdersTab : UserControl
    {
        /// <summary>
        /// Список покупателей.
        /// </summary>
        private List<Customer> _customers = new List<Customer>();

        /// <summary>
        /// Общий список всех заказов.
        /// </summary>
        private List<Order> _orders = new List<Order>();

        /// <summary>
        /// Текущий выбранный заказ.
        /// </summary>
        private Order _currentOrder = null;

        private PriorityOrder _selectedPriorityOrder = null;

        /// <summary>
        /// Возвращает и задаёт список покупателей.
        /// </summary>
        public List<Customer> Customers
        {
            get { return _customers; }
            set
            {
                _customers = value;
                RefreshData();
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="OrdersTab"/>.
        /// </summary>
        public OrdersTab()
        {
            InitializeComponent();

            // Заполняем ComboBox статусами заказа
            StatusComboBox.DataSource = Enum.GetValues(typeof(OrderStatus));

            // Привязка событий
            OrdersDataGridView.SelectionChanged += OrdersDataGridView_SelectionChanged;
            StatusComboBox.SelectedIndexChanged += StatusComboBox_SelectedIndexChanged;

            // Запрет сортировки по клику (чтобы индексы не путались)
            foreach (DataGridViewColumn column in OrdersDataGridView.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            DeliveryTimeComboBox.DataSource = Enum.GetValues(typeof(DeliveryTime));
            DeliveryTimeComboBox.Format += DeliveryTimeComboBox_Format;
            DeliveryTimeComboBox.SelectedIndexChanged += DeliveryTimeComboBox_SelectedIndexChanged;
        }

        /// <summary>
        /// Обновляет данные на вкладке.
        /// </summary>
        public void RefreshData()
        {
            UpdateOrders();

            if (OrdersDataGridView.Rows.Count > 0)
            {
                OrdersDataGridView.Rows[0].Selected = true;
            }
            else
            {
                ClearDetails();
            }
        }

        /// <summary>
        /// Собирает все заказы ото всех покупателей и обновляет таблицу.
        /// </summary>
        private void UpdateOrders()
        {
            _orders.Clear();
            OrdersDataGridView.Rows.Clear();

            if (_customers == null) return;

            foreach (var customer in _customers)
            {
                foreach (var order in customer.Orders)
                {
                    _orders.Add(order);

                    // Добавляем строку в таблицу (порядок должен совпадать с порядком столбцов)
                    OrdersDataGridView.Rows.Add(
                        order.Id,
                        order.Date.ToString("g"),
                        order.Status,
                        customer.Fullname,
                        order.Address.ToString(),
                        order.Amount.ToString("F2")
                    );
                }
            }
        }

        /// <summary>
        /// Обработчик выбора заказа в таблице.
        /// </summary>
        private void OrdersDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (OrdersDataGridView.SelectedRows.Count == 0) return;

            int index = OrdersDataGridView.SelectedRows[0].Index;

            // Проверка на выход за границы
            if (index >= 0 && index < _orders.Count)
            {
                _currentOrder = _orders[index];

                // ПРОВЕРКА НА НАСЛЕДОВАНИЕ
                _selectedPriorityOrder = _currentOrder as PriorityOrder;

                // Показываем данные
                IdTextBox.Text = _currentOrder.Id.ToString();
                CreatedTextBox.Text = _currentOrder.Date.ToString("g");
                StatusComboBox.SelectedItem = _currentOrder.Status;
                OrderAddressControl.Address = _currentOrder.Address;

                OrderItemsListBox.Items.Clear();
                foreach (var item in _currentOrder.Items)
                    OrderItemsListBox.Items.Add($"{item.Name} - {item.Cost}");

                AmountLabel.Text = _currentOrder.Amount.ToString("F2");

                // Показываем/скрываем панель времени доставки
                if (_selectedPriorityOrder != null)
                {
                    PanelPriority.Visible = true;
                    DeliveryTimeComboBox.SelectedItem = _selectedPriorityOrder.DeliveryTime;
                }
                else
                {
                    PanelPriority.Visible = false;
                }
            }
        }

        /// <summary>
        /// Отображает детали выбранного заказа на правой панели.
        /// </summary>
        private void ShowOrderDetails()
        {
            if (_currentOrder == null) return;

            IdTextBox.Text = _currentOrder.Id.ToString();
            CreatedTextBox.Text = _currentOrder.Date.ToString("g");
            StatusComboBox.SelectedItem = _currentOrder.Status;
            OrderAddressControl.Address = _currentOrder.Address;

            OrderItemsListBox.Items.Clear();
            foreach (var item in _currentOrder.Items)
                OrderItemsListBox.Items.Add($"{item.Name} - {item.Cost}");
            AmountLabel.Text = _currentOrder.Amount.ToString("F2");

            // Логика для приоритетных заказов
            if (_selectedPriorityOrder != null)
            {
                PanelPriority.Visible = true;
                DeliveryTimeComboBox.SelectedItem = _selectedPriorityOrder.DeliveryTime;
            }
            else
            {
                PanelPriority.Visible = false;
                _selectedPriorityOrder = null;
            }
        }

        /// <summary>
        /// Обработчик изменения статуса заказа.
        /// </summary>
        private void StatusComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_currentOrder == null || StatusComboBox.SelectedItem == null) return;

            // Меняем статус в модели
            _currentOrder.Status = (OrderStatus)StatusComboBox.SelectedItem;

            // Обновляем статус в таблице, чтобы не приходилось перезагружать всю вкладку
            if (OrdersDataGridView.SelectedRows.Count > 0)
            {
                OrdersDataGridView.SelectedRows[0].Cells[2].Value = _currentOrder.Status;
            }
        }

        /// <summary>
        /// Очищает правую панель, если заказов нет.
        /// </summary>
        private void ClearDetails()
        {
            _currentOrder = null;
            IdTextBox.Clear();
            CreatedTextBox.Clear();
            StatusComboBox.SelectedIndex = -1;
            OrderItemsListBox.Items.Clear();
            AmountLabel.Text = "0,00";
        }

        private void DeliveryTimeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_selectedPriorityOrder == null) return;

            // Сохраняем новое время в приоритетный заказ
            _selectedPriorityOrder.DeliveryTime = (DeliveryTime)DeliveryTimeComboBox.SelectedItem;
        }

        /// <summary>
        /// Заменяет системные имена перечисления на красивый текст для ComboBox.
        /// </summary>
        private void DeliveryTimeComboBox_Format(object sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is DeliveryTime time)
            {
                switch (time)
                {
                    case DeliveryTime.NineToEleven:
                        e.Value = "9:00 – 11:00";
                        break;
                    case DeliveryTime.ElevenToThirteen:
                        e.Value = "11:00 – 13:00";
                        break;
                    case DeliveryTime.ThirteenToFifteen:
                        e.Value = "13:00 – 15:00";
                        break;
                    case DeliveryTime.FifteenToSeventeen:
                        e.Value = "15:00 – 17:00";
                        break;
                    case DeliveryTime.SeventeenToNineteen:
                        e.Value = "17:00 – 19:00";
                        break;
                    case DeliveryTime.NineteenToTwentyOne:
                        e.Value = "19:00 – 21:00";
                        break;
                }
            }
        }
    }
}