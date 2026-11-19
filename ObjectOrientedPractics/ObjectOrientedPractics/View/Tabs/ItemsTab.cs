using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;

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
        /// Возвращает и задаёт список товаров вкладки.
        /// </summary>
        public List<Item> Items
        {
            get { return _items; }
            set
            {
                _items = value;
                UpdateListBox();
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="ItemsTab"/>.
        /// </summary>
        public ItemsTab()
        {
            InitializeComponent();

            // Заполняем ComboBox значениями перечисления Category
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
        /// Очищает поля ввода и сбрасывает текущий выбранный элемент.
        /// </summary>
        private void ClearInputs()
        {
            // Сначала обнуляем ссылку на текущий товар,
            // чтобы обработчик ComboBox сразу вышел по проверке null
            _currentItem = null;

            IdTextBox.Clear();
            CostTextBox.Clear();
            NameTextBox.Clear();
            InfoTextBox.Clear();

            // Сбрасываем ComboBox в первый элемент перечисления
            CategoryComboBox.SelectedIndex = 0;

            // Сбрасываем подсветку
            IdTextBox.BackColor = Color.White;
            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            InfoTextBox.BackColor = Color.White;

            // Сбрасываем выделение в ListBox
            ItemsListBox.SelectedIndex = -1;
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

            // Парсинг стоимости (точка или запятая)
            double cost;
            if (!double.TryParse(CostTextBox.Text, out cost))
            {
                if (!double.TryParse(CostTextBox.Text,
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out cost))
                {
                    CostTextBox.BackColor = Color.Red;
                    MessageBox.Show($"\"{CostTextBox.Text}\" — не число. Введите стоимость цифрами.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Проверка категории
            if (CategoryComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию товара.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = NameTextBox.Text;
            string info = InfoTextBox.Text;
            Category category = (Category)CategoryComboBox.SelectedItem;

            try
            {
                if (_currentItem == null)
                {
                    // Создание нового товара
                    Item newItem = new Item(name, info, cost, category);
                    _items.Add(newItem);
                    UpdateListBox(_items.Count - 1);
                }
                else
                {
                    // Редактирование существующего
                    _currentItem.Name = name;
                    _currentItem.Info = info;
                    _currentItem.Cost = cost;
                    _currentItem.Category = category;
                    UpdateListBox(ItemsListBox.SelectedIndex);
                }

                ClearInputs();
            }
            catch (ArgumentException ex)
            {
                // Подсветка по тексту исключения из класса
                if (ex.Message.Contains(nameof(Item.Name)))
                    NameTextBox.BackColor = Color.Red;
                if (ex.Message.Contains(nameof(Item.Info)))
                    InfoTextBox.BackColor = Color.Red;
                if (ex.Message.Contains("Стоимость"))
                    CostTextBox.BackColor = Color.Red;

                MessageBox.Show(ex.Message, "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Ловим всё остальное, чтобы программа не падала
                MessageBox.Show($"{ex.GetType().Name}: {ex.Message}\n\n{ex.StackTrace}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки <c>Remove</c>.
        /// Удаляет выбранный товар из списка.
        /// </summary>
        private void RemoveButton_Click(object sender, EventArgs e)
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

            // Синхронизируем ComboBox с категорией выбранного товара
            CategoryComboBox.SelectedItem = _currentItem.Category;

            // Сброс подсветки
            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            InfoTextBox.BackColor = Color.White;
        }

        /// <summary>
        /// Обработчик изменения выбранной категории товара.
        /// Присваивает выбранную категорию текущему товару.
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
