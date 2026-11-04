using System;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.View.Tabs;

namespace ObjectOrientedPractics
{
    /// <summary>
    /// Главная форма приложения.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// Хранит данные магазина: товары и покупателей.
        /// </summary>
        private Store _store = new Store();

        /// <summary>
        /// Создаёт экземпляр класса <see cref="MainForm"/>.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            // Передаем данные на вкладку Товаров
            ItemsTab.Items = _store.Items;

            // Передаем данные на вкладку Покупателей
            CustomersTab.Customers = _store.Customers;

            // Передаем данные на вкладку Корзин (товары и покупатели)
            CartsTab.Items = _store.Items;
            CartsTab.Customers = _store.Customers;

            // Передаем данные на вкладку Заказов (нужен список покупателей)
            OrdersTab.Customers = _store.Customers;

            PriorityOrdersTab.Items = _store.Items;

            // Подписываемся на событие переключения вкладок, 
            // чтобы обновлять данные на вкладках Корзин и Заказов при переходе на них.
            MainTabControl.SelectedIndexChanged += MainTabControl_SelectedIndexChanged;
        }

        /// <summary>
        /// Обработчик события переключения вкладок.
        /// Вызывает обновление интерфейса на вкладках при переходе на них.
        /// </summary>
        private void MainTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Если открыта вкладка Корзин
            if (MainTabControl.SelectedTab == CartsTabPage)
            {
                CartsTab.RefreshData();
            }
            // Если открыта вкладка Заказов
            else if (MainTabControl.SelectedTab == OrdersTabPage)
            {
                OrdersTab.RefreshData();
            }
        }
    }
}
