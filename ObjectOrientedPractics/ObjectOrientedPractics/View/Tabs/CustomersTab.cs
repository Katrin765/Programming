using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.View.Controls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Пользовательский элемент управления для работы с покупателями.
    /// </summary>
    public partial class CustomersTab : UserControl
    {
        /// <summary>
        /// Список покупателей.
        /// </summary>
        private List<Customer> _customers = new List<Customer>();

        /// <summary>
        /// Текущий выбранный покупатель.
        /// </summary>
        private Customer _currentCustomer = null;

        /// <summary>
        /// Возвращает и задаёт список покупателей вкладки.
        /// </summary>
        public List<Customer> Customers
        {
            get { return _customers; }
            set
            {
                _customers = value;
                UpdateListBox();
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="CustomersTab"/>.
        /// </summary>
        public CustomersTab()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обновляет содержимое списка покупателей.
        /// </summary>
        /// <param name="selectedIndex">
        /// Индекс элемента, который нужно выделить после обновления.
        /// Значение -1< означает, что выделять ничего не нужно.
        /// </param>
        private void UpdateListBox(int selectedIndex = -1)
        {
            CustomersListBox.Items.Clear();
            foreach (var customer in _customers)
            {
                CustomersListBox.Items.Add($"{customer.Id}: {customer.Fullname}");
            }
            if (selectedIndex >= 0 && selectedIndex < CustomersListBox.Items.Count)
            {
                CustomersListBox.SelectedIndex = selectedIndex;
            }
        }

        /// <summary>
        /// Очищает поля ввода и сбрасывает текущий выбранный элемент.
        /// </summary>
        private void ClearInputs()
        {
            // Сначала обнуляем ссылку на текущего покупателя
            _currentCustomer = null;

            IDTextBox.Clear();
            FullNameTextBox.Clear();
            AddressControl.Address = new Address();
            IsPriorityCheckBox.Checked = false;

            FullNameTextBox.BackColor = Color.White;

            CustomersListBox.SelectedIndex = -1;
        }

        /// <summary>
        /// Обработчик нажатия кнопки Add.
        /// Создаёт нового покупателя или сохраняет изменения существующего.
        /// </summary>
        private void AddButton_Click(object sender, EventArgs e)
        {
            FullNameTextBox.BackColor = Color.White;

            // Читаем, стоит ли галочка "Is Priority"
            bool isPriority = IsPriorityCheckBox.Checked;
            string fullname = FullNameTextBox.Text;

            try
            {
                if (_currentCustomer == null)
                {
                    // Создание нового покупателя
                    Customer newCustomer = new Customer(fullname, AddressControl.Address);
                    newCustomer.IsPriority = isPriority; // Записываем флаг приоритета
                    _customers.Add(newCustomer);
                    UpdateListBox(_customers.Count - 1);
                }
                else
                {
                    // Редактирование существующего
                    _currentCustomer.Fullname = fullname;
                    _currentCustomer.Address = AddressControl.Address;
                    _currentCustomer.IsPriority = isPriority; // Обновляем флаг
                    UpdateListBox(CustomersListBox.SelectedIndex);
                }

                ClearInputs();
            }
            catch (ArgumentException ex)
            {
                if (ex.Message.Contains("Fullname"))
                    FullNameTextBox.BackColor = Color.Red;

                MessageBox.Show(ex.Message, "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.GetType().Name}: {ex.Message}\n\n{ex.StackTrace}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки <c>Remove</c>.
        /// Удаляет выбранного покупателя из списка.
        /// </summary>
        private void RemoveButton_Click(object sender, EventArgs e)
        {
            int index = CustomersListBox.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Выберите покупателя для удаления.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _customers.RemoveAt(index);
            UpdateListBox();
            ClearInputs();
        }

        /// <summary>
        /// Обработчик смены выбранного элемента в списке покупателей.
        /// Заполняет поля ввода данными выбранного покупателя.
        /// </summary>
        private void CustomersListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CustomersListBox.SelectedIndex == -1)
            {
                return;
            }

            int index = CustomersListBox.SelectedIndex;
            _currentCustomer = _customers[index];

            IDTextBox.Text = _currentCustomer.Id.ToString();
            FullNameTextBox.Text = _currentCustomer.Fullname;
            AddressControl.Address = _currentCustomer.Address;
            IsPriorityCheckBox.Checked = _currentCustomer.IsPriority;

            FullNameTextBox.BackColor = Color.White;
        }
    }
}