using System;
using System.Drawing;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;

namespace ObjectOrientedPractics.View.Controls
{
    /// <summary>
    /// Пользовательский элемент управления для редактирования адреса.
    /// </summary>
    public partial class AddressControl : UserControl
    {
        /// <summary>
        /// Адрес, отображаемый в элементе управления.
        /// </summary>
        private Address _address = new Address();

        /// <summary>
        /// Возвращает и задаёт адрес, отображаемый в элементе управления.
        /// </summary>
        public Address Address
        {
            get
            {
                if (int.TryParse(IndexTextBox.Text, out int index))
                    _address.Index = index;

                _address.Country = CountryTextBox.Text;
                _address.City = CityTextBox.Text;
                _address.Street = StreetTextBox.Text;
                _address.Building = BuildingTextBox.Text;
                _address.Apartment = ApartmentTextBox.Text;

                return _address;
            }
            set
            {
                _address = value ?? new Address();
                UpdateFields();
                ResetValidation();
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="AddressControl"/>.
        /// </summary>
        public AddressControl()
        {
            InitializeComponent();

            UpdateFields();
            ResetValidation();
        }

        /// <summary>
        /// Обновляет содержимое полей ввода на основе текущего адреса.
        /// </summary>
        private void UpdateFields()
        {
            IndexTextBox.Text = _address.Index.ToString();
            CountryTextBox.Text = _address.Country;
            CityTextBox.Text = _address.City;
            StreetTextBox.Text = _address.Street;
            BuildingTextBox.Text = _address.Building;
            ApartmentTextBox.Text = _address.Apartment;
        }

        /// <summary>
        /// Сбрасывает подсветку всех полей ввода адреса.
        /// и очищает сообщения об ошибках.
        /// </summary>
        public void ResetValidation()
        {
            IndexTextBox.BackColor = Color.White;
            CountryTextBox.BackColor = Color.White;
            CityTextBox.BackColor = Color.White;
            StreetTextBox.BackColor = Color.White;
            BuildingTextBox.BackColor = Color.White;
            ApartmentTextBox.BackColor = Color.White;

            // Очищаем сообщения об ошибках
            AddressErrorProvider.SetError(IndexTextBox, "");
            AddressErrorProvider.SetError(CountryTextBox, "");
            AddressErrorProvider.SetError(CityTextBox, "");
            AddressErrorProvider.SetError(StreetTextBox, "");
            AddressErrorProvider.SetError(BuildingTextBox, "");
            AddressErrorProvider.SetError(ApartmentTextBox, "");
        }

        /// <summary>
        /// Обработчик изменения текста в поле индекса.
        /// Проверяет корректность значения и подсвечивает поле при ошибке.
        /// </summary>

        private void IndexTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(IndexTextBox.Text, out int index) || index < 100000 || index > 999999)
            {
                AddressErrorProvider.SetError(IndexTextBox,
                    "Индекс должен быть от 100000 до 999999.");
                IndexTextBox.BackColor = Color.Red;
            }
            else
            {
                AddressErrorProvider.SetError(IndexTextBox, "");
                IndexTextBox.BackColor = Color.White;
            }
        }

        /// <summary>
        /// Обработчик изменения текста в поле страны.
        /// Проверяет корректность значения и подсвечивает поле при ошибке.
        /// </summary>
        private void CountryTextBox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CountryTextBox.Text) || CountryTextBox.Text.Length > 50)
            {
                AddressErrorProvider.SetError(CountryTextBox,
                    "Country не должен быть пустым и не длиннее 50 символов.");
                CountryTextBox.BackColor = Color.Red;
            }
            else
            {
                AddressErrorProvider.SetError(CountryTextBox, "");
                CountryTextBox.BackColor = Color.White;
            }
        }

        /// <summary>
        /// Обработчик изменения текста в поле города.
        /// Проверяет корректность значения и подсвечивает поле при ошибке.
        /// </summary>
        private void CityTextBox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CityTextBox.Text) || CityTextBox.Text.Length > 50)
            {
                AddressErrorProvider.SetError(CityTextBox,
                    "City не должен быть пустым и не длиннее 50 символов.");
                CityTextBox.BackColor = Color.Red;
            }
            else
            {
                AddressErrorProvider.SetError(CityTextBox, "");
                CityTextBox.BackColor = Color.White;
            }
        }

        /// <summary>
        /// Обработчик изменения текста в поле улицы.
        /// Проверяет корректность значения и подсвечивает поле при ошибке.
        /// </summary>
        private void StreetTextBox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(StreetTextBox.Text) || StreetTextBox.Text.Length > 100)
            {
                AddressErrorProvider.SetError(StreetTextBox,
                    "Street не должен быть пустым и не длиннее 100 символов.");
                StreetTextBox.BackColor = Color.Red;
            }
            else
            {
                AddressErrorProvider.SetError(StreetTextBox, "");
                StreetTextBox.BackColor = Color.White;
            }
        }

        /// <summary>
        /// Обработчик изменения текста в поле номера дома.
        /// Проверяет корректность значения и подсвечивает поле при ошибке.
        /// </summary>
        private void BuildingTextBox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(BuildingTextBox.Text) || BuildingTextBox.Text.Length > 10)
            {
                AddressErrorProvider.SetError(BuildingTextBox,
                    "Building не должен быть пустым и не длиннее 10 символов.");
                BuildingTextBox.BackColor = Color.Red;
            }
            else
            {
                AddressErrorProvider.SetError(BuildingTextBox, "");
                BuildingTextBox.BackColor = Color.White;
            }
        }

        /// <summary>
        /// Обработчик изменения текста в поле номера квартиры.
        /// Проверяет корректность значения и подсвечивает поле при ошибке.
        /// </summary>
        private void ApartmentTextBox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ApartmentTextBox.Text) || ApartmentTextBox.Text.Length > 10)
            {
                AddressErrorProvider.SetError(ApartmentTextBox,
                    "Apartment не должен быть пустым и не длиннее 10 символов.");
                ApartmentTextBox.BackColor = Color.Red;
            }
            else
            {
                AddressErrorProvider.SetError(ApartmentTextBox, "");
                ApartmentTextBox.BackColor = Color.White;
            }
        }
    }
}