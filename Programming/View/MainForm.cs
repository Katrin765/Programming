// Подключение областей видимостей
using Programming.Model;
using Programming.Model.Enums;
using Programming.Model.Geometry;
using System.ComponentModel.DataAnnotations;
using System.Drawing.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Movie = Programming.Model.Movie;
using Rectangle = Programming.Model.Geometry.Rectangle;

namespace Programming
{
    /// <summary>
    /// Главная форма приложения, которая содержит вкладки с прямоугольниками и фильмами
    /// </summary>
    public partial class MainForm : Form
    {
        // Списки
        private List<Rectangle> _rectangleList = new List<Rectangle>();
        private List<Panel> _rectanglePanels = new List<Panel>();
        private Rectangle _currentRectangles;
        private int _nextId = 1;
        private Random _rand = new Random();
        /// <summary>
        /// Словарь для сопоставления отображаемого имени перечисления с соотверствующим типом перечисления.
        /// </summary>
        private Dictionary<string, Type> enumTypes;

        // Поля для прямоугольников
        private Rectangle[] _rectangles; // Массив прямоугольников
        private Rectangle _currentRectangle; // Текущий выбранный прямоугольник

        private Random _random; // Генератор случайных чисел

        // Поля для фильмов
        private Movie[] _movies; // Массив фильмов
        private Movie _currentMovie; // Текущий выбранный фильм
        public MainForm()
        {
            InitializeComponent();
            // Подписка на события(если не заданы в дизайнере)
            buttonAddRec.Click += button1_Click;
            buttonRemoveRec.Click += ButtonRemoveRec_Click;
            listBoxRectangle.SelectedIndexChanged += ListBoxRectangle_SelectedIndexChanged;

            // Подписка на TextChanged для полей редактирования
            textBoxXRec.TextChanged += TextBoxX_TextChanged;
            textBoxYRec.TextChanged += TextBoxY_TextChanged;
            textBoxWidthRec.TextChanged += TextBoxWidth_TextChanged;
            textBoxHeightRec.TextChanged += TextBoxHeight_TextChanged;

            // Инициализация словаря типов перечислений
            InitializeEnumTypes();
            // Загрузка названий перечислений в левый список
            LoadEnums();
            // Подписка на события 
            this.EnumsListBox.SelectedIndexChanged += EnumsListBox_SelectedIndexChanged;
            this.ValuesListBox.SelectedIndexChanged += ValuesListBox_SelectedIndexChanged;
            // Заполнение выпадающего списка времён года
            LoadSeasons();

            _random = new Random();
            // Подписка на события для прямоугольников
            listBoxRectangles.SelectedIndexChanged += listBoxRectangles_SelectedIndexChanged;
            textBoxLength.TextChanged += textBoxLength_TextChanged;
            textBoxWidth.TextChanged += textBoxWidth_TextChanged;
            textBoxColor.TextChanged += textBoxColor_TextChanged;
            buttonFind.Click += buttonFind_Click;
            // Подписка для события для фильмов
            listBoxMovies.SelectedIndexChanged += listBoxMovies_SelectedIndexChanged;
            textBoxMovieTitle.TextChanged += textBoxMovieTitle_TextChanged;
            textBoxMovieDuration.TextChanged += textBoxMovieDuration_TextChanged;
            textBoxMovieYear.TextChanged += textBoxMovieYear_TextChanged;
            textBoxGenre.TextChanged += textBoxMovieGenre_TextChanged;
            textBoxRating.TextChanged += textBoxMovieRating_TextChanged;
            buttonFindMovie.Click += buttonFindMovie_Click;
            // Выбор первого элемента по умолчанию
            if (listBoxRectangles.Items.Count > 0)
                listBoxRectangles.SelectedIndex = 0;
            if (listBoxMovies.Items.Count > 0)
                listBoxMovies.SelectedIndex = 0;

            // Создание массива прямоугольников со случайными значениями и заполнение ListBox
            _rectangles = new Rectangle[5];
            for (int i = 0; i < _rectangles.Length; i++)
            {
                _rectangles[i] = new Rectangle
                {
                    Length = _random.Next(1, 101),
                    Width = _random.Next(1, 101),
                    Color = "Orange"
                };
            }
            listBoxRectangles.Items.Clear();
            for (int i = 0; i < _rectangles.Length; i++)
            {
                listBoxRectangles.Items.Add($"Rectangles {i + 1}");
            }
            if (listBoxRectangles.Items.Count > 0)
            {
                listBoxRectangles.SelectedIndex = 0;
            }

            // Создание массива фильмов со случайными значениями и заполнение ListBox
            int currentYear = DateTime.Now.Year;
            _movies = new Movie[5];
            for (int i = 0; i < _movies.Length; i++)
            {
                _movies[i] = new Movie
                {
                    Title = $"Movie {i + 1}",
                    Duration = _random.Next(60, 181),
                    Year = _random.Next(1900, currentYear + 1),
                    Genre = "Drama",
                    Rating = _random.Next(0, 11)
                };
            }
            listBoxMovies.Items.Clear();
            for (int i = 0; i < _movies.Length; i++)
            {
                listBoxMovies.Items.Add($"Movie {i + 1}");
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var newRect = new Rectangle
            {
                Id = _nextId++,
                X = _rand.Next(10, 300),
                Y = _rand.Next(10, 300),
                Width = _rand.Next(30, 100),
                Height = _rand.Next(30, 100)
            };
            _rectangleList.Add(newRect);

            Panel panel = new Panel
            {
                Location = new Point((int)newRect.X, (int)newRect.Y),
                Size = new Size((int)newRect.Width, (int)newRect.Height),
                BackColor = System.Drawing.Color.FromArgb(127, 127, 255, 127), // зелёный
                BorderStyle = BorderStyle.FixedSingle
            };
            panelCanvas.Controls.Add(panel);
            _rectanglePanels.Add(panel);

            UpdateRectanglesListBox();
            listBoxRectangle.SelectedIndex = listBoxRectangle.Items.Count - 1;
            FindCollisions();  // перекрасить пары
        }
        private void ButtonRemoveRec_Click(object sender, EventArgs e)
        {
            if (listBoxRectangle.SelectedIndex == -1) return;
            int idx = listBoxRectangle.SelectedIndex;
            // Удаляем панель с канвы и из списка
            Panel p = _rectanglePanels[idx];
            panelCanvas.Controls.Remove(p);
            p.Dispose();
            _rectanglePanels.RemoveAt(idx);
            _rectangleList.RemoveAt(idx);
            UpdateRectanglesListBox();

            if (_rectangleList.Count > 0)
                listBoxRectangle.SelectedIndex = 0;
            else
                ClearRectangleInfo();
            FindCollisions();
        }
        private void ListBoxRectangle_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxRectangle.SelectedIndex == -1 || _rectangleList.Count == 0)
            {
                _currentRectangles = null;
                ClearRectangleInfo();
                return;
            }
            _currentRectangles = _rectangleList[listBoxRectangle.SelectedIndex];
            DisplayCurrentRectangle();
        }
        private void DisplayCurrentRectangle()
        {
            if (_currentRectangles == null) return;
            textBoxID.Text = _currentRectangles.Id.ToString();     // Id
            textBoxXRec.Text = _currentRectangles.X.ToString();       // X
            textBoxYRec.Text = _currentRectangles.Y.ToString();       // Y
            textBoxWidthRec.Text = _currentRectangles.Width.ToString();// Width
            textBoxHeightRec.Text = _currentRectangles.Height.ToString();// Height

            // Сброс фона
            textBoxXRec.BackColor = System.Drawing.Color.White;
            textBoxYRec.BackColor = System.Drawing.Color.White;
            textBoxWidthRec.BackColor = System.Drawing.Color.White;
            textBoxHeightRec.BackColor = System.Drawing.Color.White;
        }
        private void ClearRectangleInfo()
        {
            textBoxID.Text = "";
            textBoxXRec.Text = "";
            textBoxYRec.Text = "";
            textBoxWidthRec.Text = "";
            textBoxHeightRec.Text = "";
        }
        private void UpdateRectanglesListBox()
        {
            listBoxRectangle.Items.Clear();
            foreach (var rect in _rectangleList)
            {
                string item = $"{rect.Id}: (X={rect.X}; Y={rect.Y}; W={rect.Width}; H={rect.Height})";
                listBoxRectangle.Items.Add(item);
            }
        }
        private void UpdateListBoxItem(int index)
        {
            if (index < 0 || index >= _rectangleList.Count) return;
            var rect = _rectangleList[index];
            listBoxRectangle.Items[index] = $"{rect.Id}: (X={rect.X}; Y={rect.Y}; W={rect.Width}; H={rect.Height})";
        }
        private void UpdateCurrentRectanglePanel()
        {
            if (_currentRectangles == null) return;
            int idx = listBoxRectangle.SelectedIndex;
            if (idx < 0 || idx >= _rectanglePanels.Count) return;
            Panel panel = _rectanglePanels[idx];
            panel.Location = new Point((int)_currentRectangles.X, (int)_currentRectangles.Y);
            panel.Size = new Size((int)_currentRectangles.Width, (int)_currentRectangles.Height);
        }
        private void TextBoxX_TextChanged(object sender, EventArgs e)
        {
            if (_currentRectangles == null) return;
            if (double.TryParse(textBoxXRec.Text, out double newX))
            {
                _currentRectangles.X = (int)newX;
                textBoxXRec.BackColor = System.Drawing.Color.White;
                UpdateListBoxItem(listBoxRectangle.SelectedIndex);
                UpdateCurrentRectanglePanel();
                FindCollisions();
            }
            else
            {
                textBoxXRec.BackColor = System.Drawing.Color.LightPink;
            }
        }
        private void TextBoxY_TextChanged(object sender, EventArgs e)
        {
            if (_currentRectangles == null) return;
            if (double.TryParse(textBoxYRec.Text, out double newY))
            {
                _currentRectangles.Y = (int)newY;
                textBoxYRec.BackColor = System.Drawing.Color.White;
                UpdateListBoxItem(listBoxRectangle.SelectedIndex);
                UpdateCurrentRectanglePanel();
                FindCollisions();
            }
            else
            {
                textBoxYRec.BackColor = System.Drawing.Color.LightPink;
            }
        }
        private void TextBoxWidth_TextChanged(object sender, EventArgs e)
        {
            if (_currentRectangles == null) return;
            if (double.TryParse(textBoxWidthRec.Text, out double newWidth) && newWidth > 0)
            {
                _currentRectangles.Width = newWidth;
                textBoxWidthRec.BackColor = System.Drawing.Color.White;
                UpdateListBoxItem(listBoxRectangle.SelectedIndex);
                UpdateCurrentRectanglePanel();
                FindCollisions();
            }
            else
            {
                textBoxWidthRec.BackColor = System.Drawing.Color.LightPink;
            }
        }
        private void TextBoxHeight_TextChanged(object sender, EventArgs e)
        {
            if (_currentRectangles == null) return;
            if (double.TryParse(textBoxHeightRec.Text, out double newHeight) && newHeight > 0)
            {
                _currentRectangles.Height = newHeight;
                textBoxHeightRec.BackColor = System.Drawing.Color.White;
                UpdateListBoxItem(listBoxRectangle.SelectedIndex);
                UpdateCurrentRectanglePanel();
                FindCollisions();
            }
            else
            {
                textBoxHeightRec.BackColor = System.Drawing.Color.LightPink;
            }
        }
        private void FindCollisions()
        {
            // Сначала все зелёные
            foreach (var panel in _rectanglePanels)
                panel.BackColor = System.Drawing.Color.FromArgb(127, 127, 255, 127);

            // Двойной цикл по всем парам
            for (int i = 0; i < _rectangleList.Count; i++)
            {
                for (int j = i + 1; j < _rectangleList.Count; j++)
                {
                    if (CollisionManager.IsCollision(_rectangleList[i], _rectangleList[j]))
                    {
                        _rectanglePanels[i].BackColor = System.Drawing.Color.FromArgb(127, 255, 127, 127);
                        _rectanglePanels[j].BackColor = System.Drawing.Color.FromArgb(127, 255, 127, 127);
                    }
                }
            }
        }





        //public static bool IsCollision(Rectangle r1, Rectangle r2)
        //{
            // Пересечение по оси X
            //bool xOverlap = r1.X < r2.X + r2.Width && r1.X + r1.Width > r2.X;
            // Пересечение по оси Y
            //bool yOverlap = r1.Y < r2.Y + r2.Height && r1.Y + r1.Height > r2.Y;
            // Пересекаются, если есть перекрытие по обеим осям
            //return xOverlap && yOverlap;
        //}


        /// <summary>
        /// Инициализация словаря enumType. Связывание строк левого списка с типами перечислений
        /// </summary>
        private void InitializeEnumTypes()
        {
            enumTypes = new Dictionary<string, Type>
            {
                { "Color", typeof(Model.Enums.Color) },
                { "EducationForm", typeof(StudyForm) },
                { "Genre", typeof(Genre) },
                { "Manufactures", typeof(SmartphoneManufacturer) },
                { "Season", typeof(Season) },
                { "Weekday", typeof(Weekday) },
            };
        }
        /// <summary>
        /// Заполнение левого списка названиями перечислений. 
        /// Установление первого элемента выбранным по умолчанию.
        /// </summary>
        private void LoadEnums()
        {
            EnumsListBox.Items.AddRange(new string[]
            {
                "Color",
                "EducationForm",
                "Genre",
                "Manufactures",
                "Season",
                "Weekday"
            });

            if (EnumsListBox.Items.Count > 0)
            {
                EnumsListBox.SelectedIndex = 0;
            }
        }
        /// <summary>
        /// Переключение перечисления и заполнение правого списка значениями выбранного перечисления
        /// </summary>
        private void EnumsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (EnumsListBox.SelectedItem == null) return;
            string selectedEnumName = EnumsListBox.SelectedItem.ToString();
            Type enumType = GetEnumTypeByName(selectedEnumName);
            if (enumType != null)
            {
                // Все значения перечисления
                Array enumValues = Enum.GetValues(enumType);
                ValuesListBox.Items.Clear();
                foreach (var value in enumValues)
                {
                    // Добавляем объект перечисления
                    ValuesListBox.Items.Add(value);
                }
                // Очистка поля числового значения
                IntValueTextBox.Clear();
            }
        }
        /// <summary>
        /// Выбор конкретного значения перечисления. Отображение целочисленного значения выбранного элемента
        /// </summary>
        private void ValuesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ValuesListBox.SelectedItem == null)
            {
                IntValueTextBox.Text = "";
                return;
            }
            // SelectedItem хранит объект перечисления
            string selectedEnumName = EnumsListBox.SelectedItem.ToString();
            Type enumType = GetEnumTypeByName(selectedEnumName);
            object selectedValue = ValuesListBox.SelectedItem;
            if (enumType != null && selectedValue != null)
            {
                int intValue = (int)selectedValue;
                IntValueTextBox.Text = intValue.ToString();
            }
        }
        private Type GetEnumTypeByName(string name)
        {
            return enumTypes.ContainsKey(name) ? enumTypes[name] : null;
        }
        /// <summary>
        /// Заполнение выпадающего списка SeasonComboBox значениями перечисления Season. 
        /// Установление первого элементам выбранным.
        /// </summary>
        private void LoadSeasons()
        {
            Array seasons = Enum.GetValues(typeof(Season));
            foreach (Season season in seasons)
            {
                SeasonComboBox.Items.Add(season);
            }
            if (SeasonComboBox.Items.Count > 0)
            {
                SeasonComboBox.SelectedIndex = 0;
            }
        }
        /// <summary>
        /// Обработка изменения выбранного элемента в списке прямоугольников
        /// Отображение значение в текстовых полях
        /// </summary>
        private void listBoxRectangles_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = listBoxRectangles.SelectedIndex;
            if (index == -1) return;
            _currentRectangle = _rectangles[index];
            // Отключение обработчиков, для избежания рекурсии
            textBoxLength.TextChanged -= textBoxLength_TextChanged;
            textBoxWidth.TextChanged -= textBoxWidth_TextChanged;
            textBoxColor.TextChanged -= textBoxColor_TextChanged;

            textBoxLength.Text = _currentRectangle.Length.ToString();
            textBoxWidth.Text = _currentRectangle.Width.ToString();
            textBoxColor.Text = _currentRectangle.Color.ToString();

            textBoxCenterX.Text = _currentRectangle.Center.X.ToString();
            textBoxCenterY.Text = _currentRectangle.Center.Y.ToString();

            textBoxRectangleId.Text = _currentRectangle.Id.ToString();

            // Сброс цвета фона
            textBoxLength.BackColor = System.Drawing.Color.White;
            textBoxWidth.BackColor = System.Drawing.Color.White;
            textBoxColor.BackColor = System.Drawing.Color.White;

            textBoxLength.TextChanged += textBoxLength_TextChanged;
            textBoxWidth.TextChanged += textBoxWidth_TextChanged;
            textBoxColor.TextChanged += textBoxColor_TextChanged;
        }
        /// <summary>
        /// Обработка изменения теста в поле "Length"
        /// </summary>
        private void textBoxLength_TextChanged(object sender, EventArgs e)
        {
            if (_currentRectangle == null) return;
            try
            {
                double value = double.Parse(textBoxLength.Text);
                _currentRectangle.Length = value;
                textBoxLength.BackColor = System.Drawing.Color.White;

                textBoxCenterX.Text = _currentRectangle.Center.X.ToString();
                textBoxCenterY.Text = _currentRectangle.Center.Y.ToString();
            }
            catch (Exception)
            {
                textBoxLength.BackColor = System.Drawing.Color.LightPink;
            }
        }
        /// <summary>
        /// Обработка изменения теста в поле "Width"
        /// </summary>
        private void textBoxWidth_TextChanged(object sender, EventArgs e)
        {
            if (_currentRectangle == null) return;
            try
            {
                double value = double.Parse(textBoxWidth.Text);
                _currentRectangle.Width = value;
                textBoxWidth.BackColor = System.Drawing.Color.White;

                textBoxCenterX.Text = _currentRectangle.Center.X.ToString();
                textBoxCenterY.Text = _currentRectangle.Center.Y.ToString();
            }
            catch (Exception)
            {
                textBoxWidth.BackColor = System.Drawing.Color.LightPink;
            }
        }
        /// <summary>
        /// Обработка изменения теста в поле "Color"
        /// </summary>
        private void textBoxColor_TextChanged(object sender, EventArgs e)
        {
            if (_currentRectangle == null) return;
            _currentRectangle.Color = textBoxColor.Text;
        }
        /// <summary>
        /// Обработка изменения выбранного элемента в списке фильмов
        /// </summary>
        private void listBoxMovies_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = listBoxMovies.SelectedIndex;
            if (index == -1) return;
            _currentMovie = _movies[index];
            // Отключение обработчиков
            textBoxMovieTitle.TextChanged -= textBoxMovieTitle_TextChanged;
            textBoxMovieDuration.TextChanged -= textBoxMovieDuration_TextChanged;
            textBoxMovieYear.TextChanged -= textBoxMovieYear_TextChanged;
            textBoxGenre.TextChanged -= textBoxMovieGenre_TextChanged;
            textBoxRating.TextChanged -= textBoxMovieRating_TextChanged;

            textBoxMovieTitle.Text = _currentMovie.Title;
            textBoxMovieDuration.Text = _currentMovie.Duration.ToString();
            textBoxMovieYear.Text = _currentMovie.Year.ToString();
            textBoxGenre.Text = _currentMovie.Genre;
            textBoxRating.Text = _currentMovie.Rating.ToString();
            // Сброс фона
            textBoxMovieTitle.BackColor = System.Drawing.Color.White;
            textBoxMovieDuration.BackColor = System.Drawing.Color.White;
            textBoxMovieYear.BackColor = System.Drawing.Color.White;
            textBoxGenre.BackColor = System.Drawing.Color.White;
            textBoxRating.BackColor = System.Drawing.Color.White;

            textBoxMovieTitle.TextChanged += textBoxMovieTitle_TextChanged;
            textBoxMovieDuration.TextChanged += textBoxMovieDuration_TextChanged;
            textBoxMovieYear.TextChanged += textBoxMovieYear_TextChanged;
            textBoxGenre.TextChanged += textBoxMovieGenre_TextChanged;
            textBoxRating.TextChanged += textBoxMovieRating_TextChanged;
        }
        /// <summary>
        /// Обработка изменения названия фильма
        /// </summary>
        private void textBoxMovieTitle_TextChanged(object sender, EventArgs e)
        {
            if (_currentMovie == null) return;
            _currentMovie.Title = textBoxMovieTitle.Text;
        }
        /// <summary>
        /// Обработка изменения длительности фильма
        /// </summary>
        private void textBoxMovieDuration_TextChanged(object sender, EventArgs e)
        {
            if (_currentMovie == null) return;
            try
            {
                int value = int.Parse(textBoxMovieDuration.Text);
                _currentMovie.Duration = value;
                textBoxMovieDuration.BackColor = System.Drawing.Color.White;
            }
            catch
            {
                textBoxMovieDuration.BackColor = System.Drawing.Color.LightPink;
            }
        }
        /// <summary>
        /// Обработка изменения года выпуска фильма
        /// </summary>
        private void textBoxMovieYear_TextChanged(object sender, EventArgs e)
        {
            if (_currentMovie == null) return;
            try
            {
                int value = int.Parse(textBoxMovieYear.Text);
                _currentMovie.Year = value;
                textBoxMovieYear.BackColor = System.Drawing.Color.White;
            }
            catch
            {
                textBoxMovieYear.BackColor = System.Drawing.Color.LightPink;
            }
        }
        /// <summary>
        /// Обработка изменения жанра фильма
        /// </summary>
        private void textBoxMovieGenre_TextChanged(object sender, EventArgs e)
        {
            if (_currentMovie == null) return;
            _currentMovie.Genre = textBoxGenre.Text;
        }
        /// <summary>
        /// Обработка изменения рейтинга фильма
        /// </summary>
        private void textBoxMovieRating_TextChanged(object sender, EventArgs e)
        {
            if (_currentMovie == null) return;
            try
            {
                double value = double.Parse(textBoxRating.Text);
                _currentMovie.Rating = value;
                textBoxRating.BackColor = System.Drawing.Color.White;
            }
            catch
            {
                textBoxRating.BackColor = System.Drawing.Color.LightPink;
            }
        }
        /// <summary>
        /// Нахождение индекса прямоугольника с максимальной шириной
        /// </summary>
        private int FindRectangleWithMaxWidth(Rectangle[] rectangles)
        {
            if (rectangles == null || rectangles.Length == 0) return -1;
            int maxIndex = 0;
            double maxWidth = rectangles[0].Width;
            for (int i = 1; i < rectangles.Length; i++)
            {
                if (rectangles[i].Width > maxWidth)
                {
                    maxWidth = rectangles[i].Width;
                    maxIndex = i;
                }
            }
            return maxIndex;
        }
        /// <summary>
        /// Нахождение индекса фильма с максимальным рейтингом
        /// </summary>
        private int FindMovieWithMaxRating(Movie[] movies)
        {
            if (movies == null || movies.Length == 0)
                return 1;
            int maxIndex = 0;
            double maxRating = movies[0].Rating;
            for (int i = 1; i < movies.Length; i++)
            {
                if (movies[i].Rating > maxRating)
                {
                    maxRating = movies[i].Rating;
                    maxIndex = i;
                }
            }
            return maxIndex;
        }
        /// <summary>
        /// Обработка нажатия кнопки Find (поиска прямоугольника с максимальной шириной)
        /// </summary>
        private void buttonFind_Click(object sender, EventArgs e)
        {
            int index = FindRectangleWithMaxWidth(_rectangles);
            if (index != -1)
            {
                listBoxRectangles.SelectedIndex = index;
            }
            else
            {
                MessageBox.Show("Массив прямоугольников пуст!");
            }
        }
        /// <summary>
        /// Обработка нажатия кнопки Find (поиска фильма с максимальным рейтингом)
        /// </summary>
        private void buttonFindMovie_Click(object sender, EventArgs e)
        {
            int index = FindMovieWithMaxRating(_movies);
            if (index != 1)
            {
                listBoxMovies.SelectedIndex = index;
            }
            else
            {
                MessageBox.Show("Массив фильмов пуст!");
            }
        }
        /// <summary>
        /// Обработка нажатие кнопки "Parse". Выполнение парсинга введенного текста и вывод результата
        /// </summary>
        private void ParseWeekdayButton_Click_1(object sender, EventArgs e)
        {
            string input = WeekdayInputTextBox.Text.Trim();
            // Парсинг строки
            if (Enum.TryParse(input, true, out Weekday result))
            {
                int intValue = (int)result;
                WeekdayResultTextBox.Text = $"Это день недели ({result} = {intValue})";
            }
            else
            {
                WeekdayResultTextBox.Text = "Нет такого дня недели!";
            }
        }
        /// <summary>
        /// Обработка  нажатия кнопки "Go!". Выполнение различных действий
        /// </summary>
        private void SeasonGoButton_Click_1(object sender, EventArgs e)
        {
            if (SeasonComboBox.SelectedIndex == null) return;
            Season selectedSeason = (Season)SeasonComboBox.SelectedItem;
            switch (selectedSeason)
            {
                // Выводит текст "Бррр! Холодно!"
                case Season.Winter:
                    MessageBox.Show("Бррр! Холодно!");
                    break;
                // Устанавливает цвет формы
                case Season.Spring:
                    this.BackColor = System.Drawing.Color.FromArgb(0x55, 0x9c, 0x45);
                    break;
                // Выводит текст "Ура! Солнце!"
                case Season.Summer:
                    MessageBox.Show("Ура! Солнце!");
                    break;
                // Устанавливает цвет формы
                case Season.Autumn:
                    this.BackColor = System.Drawing.Color.FromArgb(0xe2, 0x9c, 0x45);
                    break;
                default:
                    break;
            }
        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void panelRectangleInfo_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void listBoxRectangle_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }
}
