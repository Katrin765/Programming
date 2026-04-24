using Programming.Model.Geometry;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Programming
{
    public partial class RectanglesCollisionControl : UserControl
    {
        // Списки
        private List<Programming.Model.Geometry.Rectangle> _rectangleList = new List<Programming.Model.Geometry.Rectangle>();
        private List<Panel> _rectanglePanels = new List<Panel>();
        private Programming.Model.Geometry.Rectangle _currentRectangles;
        private int _nextId = 1;
        private Random _rand = new Random();
        public RectanglesCollisionControl()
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
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var newRect = new Programming.Model.Geometry.Rectangle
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

        private void RectanglesCollisionControl_Load(object sender, EventArgs e)
        {

        }
    }
}
