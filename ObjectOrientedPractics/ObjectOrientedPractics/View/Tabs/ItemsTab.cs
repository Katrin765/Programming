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
    public partial class ItemsTab : UserControl
    {
        private List<Item> _items = new List<Item>();
        private Item _currentItem = null;
        public ItemsTab()
        {
            InitializeComponent();
        }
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
        private void AddButton_Click(object sender, EventArgs e)
        {

            // Сброс подсветки перед новой проверкой
            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            InfoTextBox.BackColor = Color.White;

            // Проверка Cost на уровне UI (парсинг)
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
                    // Создание — ValueValidator внутри свойств проверит всё сам
                    Item newItem = new Item(name, info, cost);
                    _items.Add(newItem);
                    UpdateListBox(_items.Count - 1);
                }
                else
                {
                    // Редактирование — тоже через свойства
                    _currentItem.Name = name;
                    _currentItem.Info = info;
                    _currentItem.Cost = cost;
                    UpdateListBox(ItemsListBox.SelectedIndex);
                }

                ClearInputs();
            }
            catch (ArgumentException ex)
            {
                // ValueValidator бросил исключение — подсвечиваем виновника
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
        private void ClearInputs()
        {
            IdTextBox.Clear();
            CostTextBox.Clear();
            NameTextBox.Clear();
            InfoTextBox.Clear();

            IdTextBox.BackColor = Color.White;
            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            InfoTextBox.BackColor = Color.White;

            ItemsListBox.SelectedIndex = -1;
            _currentItem = null;
        }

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

            CostTextBox.BackColor = Color.White;
            NameTextBox.BackColor = Color.White;
            InfoTextBox.BackColor = Color.White;
        }

        private void CostTextBox_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(CostTextBox.Text, out double cost) && cost >= 0 && cost <= 100000)
            {
                CostTextBox.BackColor = Color.White;
            }
            else
            {
                CostTextBox.BackColor = Color.Red;
            }
        }

        private void NameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(NameTextBox.Text) && NameTextBox.Text.Length <= 200)
            {
                NameTextBox.BackColor = Color.White;
            }
            else
            {
                NameTextBox.BackColor = Color.Red;
            }
        }

        private void DescriptionTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(InfoTextBox.Text) && InfoTextBox.Text.Length <= 1000)
            {
                InfoTextBox.BackColor = Color.White;
            }
            else
            {
                InfoTextBox.BackColor = Color.Red;
            }
        }
    } 
}
