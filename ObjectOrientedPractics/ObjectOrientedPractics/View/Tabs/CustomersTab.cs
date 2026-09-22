using ObjectOrientedPractics.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Пользовательский элемент для работы с покупателями.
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
        /// Значение -1 означает, что выделять ничего не нужно.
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
            IDTextBox.Clear();
            FullNameTextBox.Clear();
            AddressTextBox.Clear();
            FullNameTextBox.BackColor = Color.White;
            AddressTextBox.BackColor = Color.White;
            CustomersListBox.SelectedIndex = -1;
            _currentCustomer = null;
        }
        /// <summary>
        /// Обработчик нажатия кнопки Add.
        /// Создаёт нового покупателя или сохраняет изменения существующего.
        /// </summary>
        private void AddButton_Click(object sender, EventArgs e)
        {
            FullNameTextBox.BackColor = Color.White;
            AddressTextBox.BackColor = Color.White;
            string fullname = FullNameTextBox.Text;
            string address = AddressTextBox.Text;
            try
            {
                if (_currentCustomer == null)
                {
                    Customer newCustomer = new Customer(fullname, address);
                    _customers.Add(newCustomer);
                    UpdateListBox(_customers.Count - 1);
                }
                else
                {
                    _currentCustomer.Fullname = fullname;
                    _currentCustomer.Address = address;
                    UpdateListBox(CustomersListBox.SelectedIndex);
                }
                ClearInputs();
            }
            catch (ArgumentException ex)
            {
                if (ex.Message.Contains("Fullname"))
                    FullNameTextBox.BackColor = Color.Red;
                if (ex.Message.Contains("Address"))
                    AddressTextBox.BackColor = Color.Red;
                MessageBox.Show(ex.Message, "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // <summary>
        /// Обработчик нажатия кнопки Remove.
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
            AddressTextBox.Text = _currentCustomer.Address;
            FullNameTextBox.BackColor = Color.White;
            AddressTextBox.BackColor = Color.White;
        }
    }
}