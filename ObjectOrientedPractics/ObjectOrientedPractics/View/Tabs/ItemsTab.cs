using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Пользовательский элемент управления для работы с товарами.
    /// </summary>
    public partial class ItemsTab : UserControl
    {
        private List<Item> _items = new List<Item>();
        private List<Item> _displayedItems = new List<Item>();
        private Item _currentItem = null;

        public List<Item> Items
        {
            get { return _items; }
            set
            {
                _items = value ?? new List<Item>();
                UpdateDisplayedItems();
            }
        }

        public ItemsTab()
        {
            InitializeComponent();

            CategoryComboBox.DataSource = Enum.GetValues(typeof(Category));

            SortComboBox.Items.AddRange(new object[]
            {
                "Name",
                "Cost (Ascending)",
                "Cost (Descending)"
            });
            SortComboBox.SelectedIndex = 0;

            // Привязка событий
            FindTextBox.TextChanged += FindTextBox_TextChanged;
            SortComboBox.SelectedIndexChanged += SortComboBox_SelectedIndexChanged;
 
        }

        private void UpdateDisplayedItems()
        {
            if (_items == null) return;

            // 1. ФИЛЬТРАЦИЯ
            string searchText = FindTextBox.Text;

            List<Item> filtered = DataTools.Filter(_items, item =>
                string.IsNullOrWhiteSpace(searchText) ||
                (item.Name != null && item.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase)));

            // 2. СОРТИРОВКА
            if (SortComboBox.SelectedIndex == 1)
                _displayedItems = DataTools.Sort(filtered, DataTools.CompareByCostAsc);
            else if (SortComboBox.SelectedIndex == 2)
                _displayedItems = DataTools.Sort(filtered, DataTools.CompareByCostDesc);
            else
                _displayedItems = DataTools.Sort(filtered, DataTools.CompareByNameAsc);

            UpdateListBox();
        }

        private void UpdateListBox()
        {
            ItemsListBox.Items.Clear();
            foreach (var item in _displayedItems)
            {
                ItemsListBox.Items.Add($"{item.Id}: {item.Name}");
            }
        }

        private void ClearInputs()
        {
            _currentItem = null;

            IdTextBox.Clear();
            CostTextBox.Clear();
            NameTextBox.Clear();
            InfoTextBox.Clear();

            CategoryComboBox.SelectedIndex = 0;

            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            InfoTextBox.BackColor = Color.White;

            ItemsListBox.SelectedIndex = -1;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            InfoTextBox.BackColor = Color.White;

            // ЖЕЛЕЗНАЯ ПРОВЕРКА НА ПУСТОТУ
            if (string.IsNullOrWhiteSpace(CostTextBox.Text))
            {
                CostTextBox.BackColor = Color.Red;
                MessageBox.Show("Поле 'Cost' пустое. Введите стоимость!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double cost;
            if (!double.TryParse(CostTextBox.Text, out cost))
            {
                if (!double.TryParse(CostTextBox.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out cost))
                {
                    CostTextBox.BackColor = Color.Red;
                    MessageBox.Show($"\"{CostTextBox.Text}\" — не число.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (CategoryComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию товара.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = NameTextBox.Text;
            string info = InfoTextBox.Text;
            Category category = (Category)CategoryComboBox.SelectedItem;

            try
            {
                if (_currentItem == null)
                {
                    Item newItem = new Item(name, info, cost, category);
                    _items.Add(newItem);
                }
                else
                {
                    _currentItem.Name = name;
                    _currentItem.Info = info;
                    _currentItem.Cost = cost;
                    _currentItem.Category = category;
                }

                UpdateDisplayedItems();
                ClearInputs();

                // ДЛЯ ОТЛАДКИ: Покажет, что код дошел до конца
                MessageBox.Show("Товар успешно сохранен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                if (ex.Message.Contains(nameof(Item.Name))) NameTextBox.BackColor = Color.Red;
                if (ex.Message.Contains(nameof(Item.Info))) InfoTextBox.BackColor = Color.Red;
                if (ex.Message.Contains("Стоимость")) CostTextBox.BackColor = Color.Red;

                MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неизвестная ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RemoveButton_Click(object sender, EventArgs e)
        {
            int index = ItemsListBox.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Выберите товар для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Item itemToRemove = _displayedItems[index];
            _items.Remove(itemToRemove);

            UpdateDisplayedItems();
            ClearInputs();
        }

        private void ItemsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedIndex == -1)
            {
                return;
            }

            _currentItem = _displayedItems[ItemsListBox.SelectedIndex];

            IdTextBox.Text = _currentItem.Id.ToString();
            NameTextBox.Text = _currentItem.Name;
            InfoTextBox.Text = _currentItem.Info;
            CostTextBox.Text = _currentItem.Cost.ToString();
            CategoryComboBox.SelectedItem = _currentItem.Category;

            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            InfoTextBox.BackColor = Color.White;
        }

        private void CategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_currentItem != null)
            {
                _currentItem.Category = (Category)CategoryComboBox.SelectedItem;
            }
        }

        private void FindTextBox_TextChanged(object sender, EventArgs e)
        {
            UpdateDisplayedItems();
        }

        private void SortComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDisplayedItems();
        }
    }
}