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
        public ItemsTab()
        {
            InitializeComponent();
        }
        private void UpdateListBox(int selectedIndex = -1)
        {
            ItemsListBox.Items.Clear();
            foreach (var item in _items)
            {
                ItemsListBox.Items.Add(item.Name);
            }
            if (selectedIndex >= 0 && selectedIndex < ItemsListBox.Items.Count)
            {
                ItemsListBox.SelectedIndex = selectedIndex;
            }
        }
        private void AddButton_Click(object sender, EventArgs e)
        {
            Item newItem = new Item("Новый товар", "Описание товара", 0.0);
            _items.Add(newItem);
            UpdateListBox(_items.Count - 1);
        }
        private void RemoveButton_Click(Object sender, EventArgs e)
        {
            int index = ItemsListBox.SelectedIndex;
            if (index == -1) return;
            _items.RemoveAt(index);
            UpdateListBox();
            ClearInputs();
        }
        private void ClearInputs()
        {
            IdTextBox.Clear();
            CostTextBox.Clear();
            NameTextBox.Clear();
            DescriptionTextBox.Clear();
        }
    } 
}
