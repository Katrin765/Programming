using System;
using System.Windows.Forms;
using ObjectOrientedPractics.Model.Enums;

// ВАЖНО: Namespace должен совпадать с тем, что в Designer.cs
namespace ObjectOrientedPractics.View.Tabs.Forms
{
    /// <summary>
    /// Форма для добавления новой процентной скидки.
    /// </summary>
    public partial class AddDiscountForm : Form 
    {
        /// <summary>
        /// Возвращает выбранную пользователем категорию.
        /// </summary>
        public Category SelectedCategory
        {
            get { return (Category)CategoryComboBox.SelectedItem; }
        }

        public AddDiscountForm()
        {
            InitializeComponent();

            // Заполняем ComboBox значениями перечисления Category
            CategoryComboBox.DataSource = Enum.GetValues(typeof(Category));
        }
    }
}