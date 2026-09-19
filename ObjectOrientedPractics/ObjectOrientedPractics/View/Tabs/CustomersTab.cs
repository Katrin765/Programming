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
    public partial class CustomersTab : UserControl
    {
        private List<Customer> _customers = new List<Customer>();
        private Customer _currentCustomer = null;
        public CustomersTab()
        {
            InitializeComponent();
        }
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

        private void AddButton_Click(object sender, EventArgs e)
        {
            // Сброс подсветки перед новой проверкой
            FullNameTextBox.BackColor = Color.White;
            AddressTextBox.BackColor = Color.White;

            string fullname = FullNameTextBox.Text;
            string address = AddressTextBox.Text;

            try
            {
                if (_currentCustomer == null)
                {
                    // Создание — ValueValidator внутри свойств проверит длины
                    Customer newCustomer = new Customer(fullname, address);
                    _customers.Add(newCustomer);
                    UpdateListBox(_customers.Count - 1);
                }
                else
                {
                    // Редактирование — тоже через свойства
                    _currentCustomer.Fullname = fullname;
                    _currentCustomer.Address = address;
                    UpdateListBox(CustomersListBox.SelectedIndex);
                }

                ClearInputs();
            }
            catch (ArgumentException ex)
            {
                // Подсвечиваем поле, чьё имя упомянуто в тексте исключения
                if (ex.Message.Contains("Fullname"))
                    FullNameTextBox.BackColor = Color.Red;
                if (ex.Message.Contains("Address"))
                    AddressTextBox.BackColor = Color.Red;

                // Показываем ровно тот текст, который сформирован в классах
                MessageBox.Show(ex.Message, "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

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

            // Сброс подсветки при выборе другого покупателя
            FullNameTextBox.BackColor = Color.White;
            AddressTextBox.BackColor = Color.White;
        }
    }
}