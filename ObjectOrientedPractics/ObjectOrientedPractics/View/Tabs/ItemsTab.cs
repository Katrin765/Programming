using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Пользовательский элемент управления для работы с товарами.
    /// </summary>
    public partial class ItemsTab : UserControl
    {
        /// <summary>
        /// Список товаров.
        /// </summary>
        private List<Item> _items = new List<Item>();
        /// <summary>
        /// Текущий выбранный товар.
        /// </summary>
        private Item _currentItem = null;
        /// <summary>
        /// Создаёт экземпляр класса <see cref="ItemsTab"/>.
        /// </summary>
        public ItemsTab()
        {
            InitializeComponent();

            // Заполняем ComboBox значениями перечисления
            CategoryComboBox.DataSource = Enum.GetValues(typeof(Category));
        }
        /// <summary>
        /// Обновляет содержимое списка товаров.
        /// </summary>
        /// <param name="selectedIndex">
        /// Индекс элемента, который нужно выделить после обновления.
        /// Значение -1 означает, что выделять ничего не нужно.
        /// </param>
        private void UpdateListBox(int selectedIndex = -1)
        {
            ItemsListBox.Items.Clear();
            foreach (var item in _items)
            {
                ItemsListBox.Items.Add($"{item.Id}: {item.Name}");
            }
            if (selectedIndex >= 0 && selectedIndex < ItemsListBox.Items.Count)
            {
                ItemsListBox.SelectedIndex = selectedIndex;
            }
        }
        /// <summary>
        /// Обработчик нажатия кнопки Add.
        /// Создаёт новый товар или сохраняет изменения существующего.
        /// </summary>
        private void AddButton_Click(object sender, EventArgs e)
        {
            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            InfoTextBox.BackColor = Color.White;
            if (!double.TryParse(CostTextBox.Text, out double cost))
            {
                CostTextBox.BackColor = Color.Red;
                MessageBox.Show("Cost должен быть числом.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string name = NameTextBox.Text;
            string info = InfoTextBox.Text;
            try
            {
                if (_currentItem == null)
                {
                    Item newItem = new Item(name, info, cost, (Category)CategoryComboBox.SelectedItem);
                    _items.Add(newItem);
                    UpdateListBox(_items.Count - 1);
                }
                else
                {
                    _currentItem.Name = name;
                    _currentItem.Info = info;
                    _currentItem.Cost = cost;
                    UpdateListBox(ItemsListBox.SelectedIndex);
                }
                ClearInputs();
            }
            catch (ArgumentException ex)
            {
                if (ex.Message.Contains(nameof(Item.Name)))
                    NameTextBox.BackColor = Color.Red;
                if (ex.Message.Contains(nameof(Item.Info)))
                    InfoTextBox.BackColor = Color.Red;
                if (ex.Message.Contains(nameof(Item.Cost)))
                    CostTextBox.BackColor = Color.Red;
                MessageBox.Show(ex.Message, "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// Обработчик нажатия кнопки Remove.
        /// Удаляет выбранный товар из списка.
        /// </summary>
        private void RemoveButton_Click(Object sender, EventArgs e)
        {
            int index = ItemsListBox.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Выберите товар для удаления.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _items.RemoveAt(index);
            UpdateListBox();
            ClearInputs();
        }
        /// <summary>
        /// Очищает поля ввода и сбрасывает текущий выбранный элемент.
        /// </summary>
        private void ClearInputs()
        {
            IdTextBox.Clear();
            CostTextBox.Clear();
            NameTextBox.Clear();
            InfoTextBox.Clear();

            CategoryComboBox.SelectedIndex = 0;

            IdTextBox.BackColor = Color.White;
            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            InfoTextBox.BackColor = Color.White;

            ItemsListBox.SelectedIndex = -1;
            _currentItem = null;
        }
        /// <summary>
        /// Обработчик смены выбранного элемента в списке товаров.
        /// Заполняет поля ввода данными выбранного товара.
        /// </summary>
        private void ItemsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedIndex == -1)
            {
                return;
            }
            int index = ItemsListBox.SelectedIndex;
            _currentItem = _items[index];
            
            IdTextBox.Text = _currentItem.Id.ToString();
            NameTextBox.Text = _currentItem.Name;
            InfoTextBox.Text = _currentItem.Info;
            CostTextBox.Text = _currentItem.Cost.ToString();

            CategoryComboBox.SelectedItem = _currentItem.Category;

            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            InfoTextBox.BackColor = Color.White;
        }
        /// <summary>
        /// Обработчик изменения выбранной категории товара.
        /// </summary>
        private void CategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_currentItem == null)
            {
                return;
            }

            _currentItem.Category = (Category)CategoryComboBox.SelectedItem;
        }
    } 
}
