namespace Programming
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage3 = new TabPage();
            groupBox4 = new GroupBox();
            SeasonGoButton = new Button();
            SeasonComboBox = new ComboBox();
            label13 = new Label();
            groupBox3 = new GroupBox();
            ParseWeekdayButton = new Button();
            WeekdayResultTextBox = new TextBox();
            WeekdayInputTextBox = new TextBox();
            label12 = new Label();
            groupBox2 = new GroupBox();
            IntValueTextBox = new TextBox();
            ValuesListBox = new ListBox();
            EnumsListBox = new ListBox();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            tabPage1 = new TabPage();
            groupBox1 = new GroupBox();
            label17 = new Label();
            textBoxRectangleId = new TextBox();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            textBoxCenterY = new TextBox();
            textBoxCenterX = new TextBox();
            listBoxRectangles = new ListBox();
            textBoxColor = new TextBox();
            textBoxWidth = new TextBox();
            textBoxLength = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            buttonFind = new Button();
            tabPage2 = new TabPage();
            textBoxRating = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            textBoxGenre = new TextBox();
            buttonFindMovie = new Button();
            textBoxMovieYear = new TextBox();
            textBoxMovieDuration = new TextBox();
            textBoxMovieTitle = new TextBox();
            listBoxMovies = new ListBox();
            tabPageRestangles = new TabPage();
            label22 = new Label();
            this.textWidth = new TextBox();
            label21 = new Label();
            label20 = new Label();
            label19 = new Label();
            this.textHeigth = new TextBox();
            this.textY = new TextBox();
            this.textX = new TextBox();
            label18 = new Label();
            textBoxId = new TextBox();
            panelRectangleInfo = new Panel();
            listBoxRec = new ListBox();
            buttonAdd = new Button();
            buttonRemove = new Button();
            tabControl1.SuspendLayout();
            tabPage3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            tabPage1.SuspendLayout();
            groupBox1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPageRestangles.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPageRestangles);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 450);
            tabControl1.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(groupBox4);
            tabPage3.Controls.Add(groupBox3);
            tabPage3.Controls.Add(groupBox2);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(792, 417);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Enums";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(SeasonGoButton);
            groupBox4.Controls.Add(SeasonComboBox);
            groupBox4.Controls.Add(label13);
            groupBox4.Location = new Point(389, 274);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(387, 133);
            groupBox4.TabIndex = 2;
            groupBox4.TabStop = false;
            groupBox4.Text = "Season Handle";
            // 
            // SeasonGoButton
            // 
            SeasonGoButton.BackColor = Color.Silver;
            SeasonGoButton.Location = new Point(283, 57);
            SeasonGoButton.Name = "SeasonGoButton";
            SeasonGoButton.Size = new Size(80, 31);
            SeasonGoButton.TabIndex = 2;
            SeasonGoButton.Text = "Go!";
            SeasonGoButton.UseVisualStyleBackColor = false;
            SeasonGoButton.Click += SeasonGoButton_Click_1;
            // 
            // SeasonComboBox
            // 
            SeasonComboBox.FormattingEnabled = true;
            SeasonComboBox.Location = new Point(20, 60);
            SeasonComboBox.Name = "SeasonComboBox";
            SeasonComboBox.Size = new Size(225, 28);
            SeasonComboBox.TabIndex = 1;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(17, 27);
            label13.Name = "label13";
            label13.Size = new Size(110, 20);
            label13.TabIndex = 0;
            label13.Text = "Choose season:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(ParseWeekdayButton);
            groupBox3.Controls.Add(WeekdayResultTextBox);
            groupBox3.Controls.Add(WeekdayInputTextBox);
            groupBox3.Controls.Add(label12);
            groupBox3.Location = new Point(6, 261);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(369, 148);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "Weekday Parsing";
            // 
            // ParseWeekdayButton
            // 
            ParseWeekdayButton.BackColor = Color.Silver;
            ParseWeekdayButton.Location = new Point(269, 77);
            ParseWeekdayButton.Name = "ParseWeekdayButton";
            ParseWeekdayButton.Size = new Size(83, 51);
            ParseWeekdayButton.TabIndex = 3;
            ParseWeekdayButton.Text = "Parse";
            ParseWeekdayButton.UseVisualStyleBackColor = false;
            ParseWeekdayButton.Click += ParseWeekdayButton_Click_1;
            // 
            // WeekdayResultTextBox
            // 
            WeekdayResultTextBox.Location = new Point(6, 101);
            WeekdayResultTextBox.Name = "WeekdayResultTextBox";
            WeekdayResultTextBox.Size = new Size(241, 27);
            WeekdayResultTextBox.TabIndex = 2;
            // 
            // WeekdayInputTextBox
            // 
            WeekdayInputTextBox.Location = new Point(6, 68);
            WeekdayInputTextBox.Name = "WeekdayInputTextBox";
            WeekdayInputTextBox.Size = new Size(241, 27);
            WeekdayInputTextBox.TabIndex = 2;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(6, 23);
            label12.Name = "label12";
            label12.Size = new Size(158, 20);
            label12.TabIndex = 2;
            label12.Text = "Type value for parsing:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(IntValueTextBox);
            groupBox2.Controls.Add(ValuesListBox);
            groupBox2.Controls.Add(EnumsListBox);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label9);
            groupBox2.Location = new Point(3, 6);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(668, 249);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Enumerations";
            // 
            // IntValueTextBox
            // 
            IntValueTextBox.Location = new Point(468, 58);
            IntValueTextBox.Name = "IntValueTextBox";
            IntValueTextBox.Size = new Size(157, 27);
            IntValueTextBox.TabIndex = 5;
            // 
            // ValuesListBox
            // 
            ValuesListBox.FormattingEnabled = true;
            ValuesListBox.Location = new Point(226, 58);
            ValuesListBox.Name = "ValuesListBox";
            ValuesListBox.Size = new Size(163, 164);
            ValuesListBox.TabIndex = 4;
            // 
            // EnumsListBox
            // 
            EnumsListBox.FormattingEnabled = true;
            EnumsListBox.Location = new Point(6, 58);
            EnumsListBox.Name = "EnumsListBox";
            EnumsListBox.Size = new Size(174, 164);
            EnumsListBox.TabIndex = 3;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(468, 35);
            label11.Name = "label11";
            label11.Size = new Size(68, 20);
            label11.TabIndex = 2;
            label11.Text = "Int value:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(226, 35);
            label10.Name = "label10";
            label10.Size = new Size(100, 20);
            label10.TabIndex = 1;
            label10.Text = "Choose value:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(5, 35);
            label9.Name = "label9";
            label9.Size = new Size(149, 20);
            label9.TabIndex = 0;
            label9.Text = "Choose enumeration:";
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(groupBox1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(792, 417);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Classes";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label17);
            groupBox1.Controls.Add(textBoxRectangleId);
            groupBox1.Controls.Add(label16);
            groupBox1.Controls.Add(label15);
            groupBox1.Controls.Add(label14);
            groupBox1.Controls.Add(textBoxCenterY);
            groupBox1.Controls.Add(textBoxCenterX);
            groupBox1.Controls.Add(listBoxRectangles);
            groupBox1.Controls.Add(textBoxColor);
            groupBox1.Controls.Add(textBoxWidth);
            groupBox1.Controls.Add(textBoxLength);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(buttonFind);
            groupBox1.Location = new Point(8, 6);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 415);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Restangles";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(430, 288);
            label17.Name = "label17";
            label17.Size = new Size(25, 20);
            label17.TabIndex = 14;
            label17.Text = "Id:";
            label17.Click += label17_Click;
            // 
            // textBoxRectangleId
            // 
            textBoxRectangleId.Location = new Point(461, 288);
            textBoxRectangleId.Name = "textBoxRectangleId";
            textBoxRectangleId.ReadOnly = true;
            textBoxRectangleId.Size = new Size(182, 27);
            textBoxRectangleId.TabIndex = 13;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(428, 242);
            label16.Name = "label16";
            label16.Size = new Size(20, 20);
            label16.TabIndex = 12;
            label16.Text = "Y:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(427, 201);
            label15.Name = "label15";
            label15.Size = new Size(21, 20);
            label15.TabIndex = 11;
            label15.Text = "X:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(512, 166);
            label14.Name = "label14";
            label14.Size = new Size(55, 20);
            label14.TabIndex = 10;
            label14.Text = "Center:";
            // 
            // textBoxCenterY
            // 
            textBoxCenterY.Location = new Point(461, 242);
            textBoxCenterY.Name = "textBoxCenterY";
            textBoxCenterY.ReadOnly = true;
            textBoxCenterY.Size = new Size(185, 27);
            textBoxCenterY.TabIndex = 9;
            // 
            // textBoxCenterX
            // 
            textBoxCenterX.Location = new Point(458, 194);
            textBoxCenterX.Name = "textBoxCenterX";
            textBoxCenterX.ReadOnly = true;
            textBoxCenterX.Size = new Size(185, 27);
            textBoxCenterX.TabIndex = 8;
            // 
            // listBoxRectangles
            // 
            listBoxRectangles.FormattingEnabled = true;
            listBoxRectangles.Location = new Point(16, 37);
            listBoxRectangles.Name = "listBoxRectangles";
            listBoxRectangles.Size = new Size(226, 244);
            listBoxRectangles.TabIndex = 7;
            listBoxRectangles.SelectedIndexChanged += listBoxRectangles_SelectedIndexChanged;
            // 
            // textBoxColor
            // 
            textBoxColor.Location = new Point(458, 126);
            textBoxColor.Name = "textBoxColor";
            textBoxColor.Size = new Size(185, 27);
            textBoxColor.TabIndex = 6;
            // 
            // textBoxWidth
            // 
            textBoxWidth.Location = new Point(458, 82);
            textBoxWidth.Name = "textBoxWidth";
            textBoxWidth.Size = new Size(185, 27);
            textBoxWidth.TabIndex = 5;
            // 
            // textBoxLength
            // 
            textBoxLength.Location = new Point(458, 37);
            textBoxLength.Name = "textBoxLength";
            textBoxLength.Size = new Size(188, 27);
            textBoxLength.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(367, 126);
            label3.Name = "label3";
            label3.Size = new Size(48, 20);
            label3.TabIndex = 3;
            label3.Text = "Color:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(363, 82);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 2;
            label2.Text = "Widht:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(363, 40);
            label1.Name = "label1";
            label1.Size = new Size(57, 20);
            label1.TabIndex = 1;
            label1.Text = "Length:";
            // 
            // buttonFind
            // 
            buttonFind.Location = new Point(604, 337);
            buttonFind.Name = "buttonFind";
            buttonFind.Size = new Size(149, 49);
            buttonFind.TabIndex = 0;
            buttonFind.Text = "Find";
            buttonFind.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(textBoxRating);
            tabPage2.Controls.Add(label8);
            tabPage2.Controls.Add(label7);
            tabPage2.Controls.Add(label6);
            tabPage2.Controls.Add(label5);
            tabPage2.Controls.Add(label4);
            tabPage2.Controls.Add(textBoxGenre);
            tabPage2.Controls.Add(buttonFindMovie);
            tabPage2.Controls.Add(textBoxMovieYear);
            tabPage2.Controls.Add(textBoxMovieDuration);
            tabPage2.Controls.Add(textBoxMovieTitle);
            tabPage2.Controls.Add(listBoxMovies);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(792, 417);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Movies";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // textBoxRating
            // 
            textBoxRating.Location = new Point(466, 230);
            textBoxRating.Name = "textBoxRating";
            textBoxRating.Size = new Size(215, 27);
            textBoxRating.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(378, 228);
            label8.Name = "label8";
            label8.Size = new Size(55, 20);
            label8.TabIndex = 12;
            label8.Text = "Rating:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(379, 185);
            label7.Name = "label7";
            label7.Size = new Size(51, 20);
            label7.TabIndex = 11;
            label7.Text = "Genre:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(379, 137);
            label6.Name = "label6";
            label6.Size = new Size(40, 20);
            label6.TabIndex = 10;
            label6.Text = "Year:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(379, 94);
            label5.Name = "label5";
            label5.Size = new Size(70, 20);
            label5.TabIndex = 9;
            label5.Text = "Duration:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(379, 47);
            label4.Name = "label4";
            label4.Size = new Size(41, 20);
            label4.TabIndex = 8;
            label4.Text = "Title:";
            // 
            // textBoxGenre
            // 
            textBoxGenre.Location = new Point(461, 182);
            textBoxGenre.Name = "textBoxGenre";
            textBoxGenre.Size = new Size(218, 27);
            textBoxGenre.TabIndex = 7;
            // 
            // buttonFindMovie
            // 
            buttonFindMovie.Location = new Point(620, 327);
            buttonFindMovie.Name = "buttonFindMovie";
            buttonFindMovie.Size = new Size(140, 45);
            buttonFindMovie.TabIndex = 6;
            buttonFindMovie.Text = "Find";
            buttonFindMovie.UseVisualStyleBackColor = true;
            // 
            // textBoxMovieYear
            // 
            textBoxMovieYear.Location = new Point(461, 137);
            textBoxMovieYear.Name = "textBoxMovieYear";
            textBoxMovieYear.Size = new Size(218, 27);
            textBoxMovieYear.TabIndex = 3;
            // 
            // textBoxMovieDuration
            // 
            textBoxMovieDuration.Location = new Point(461, 94);
            textBoxMovieDuration.Name = "textBoxMovieDuration";
            textBoxMovieDuration.Size = new Size(218, 27);
            textBoxMovieDuration.TabIndex = 2;
            // 
            // textBoxMovieTitle
            // 
            textBoxMovieTitle.Location = new Point(461, 47);
            textBoxMovieTitle.Name = "textBoxMovieTitle";
            textBoxMovieTitle.Size = new Size(218, 27);
            textBoxMovieTitle.TabIndex = 1;
            // 
            // listBoxMovies
            // 
            listBoxMovies.FormattingEnabled = true;
            listBoxMovies.Location = new Point(23, 23);
            listBoxMovies.Name = "listBoxMovies";
            listBoxMovies.Size = new Size(206, 284);
            listBoxMovies.TabIndex = 0;
            // 
            // tabPageRestangles
            // 
            tabPageRestangles.Controls.Add(buttonRemove);
            tabPageRestangles.Controls.Add(buttonAdd);
            tabPageRestangles.Controls.Add(label22);
            tabPageRestangles.Controls.Add(this.textWidth);
            tabPageRestangles.Controls.Add(label21);
            tabPageRestangles.Controls.Add(label20);
            tabPageRestangles.Controls.Add(label19);
            tabPageRestangles.Controls.Add(this.textHeigth);
            tabPageRestangles.Controls.Add(this.textY);
            tabPageRestangles.Controls.Add(this.textX);
            tabPageRestangles.Controls.Add(label18);
            tabPageRestangles.Controls.Add(textBoxId);
            tabPageRestangles.Controls.Add(panelRectangleInfo);
            tabPageRestangles.Controls.Add(listBoxRec);
            tabPageRestangles.Location = new Point(4, 29);
            tabPageRestangles.Name = "tabPageRestangles";
            tabPageRestangles.Padding = new Padding(3);
            tabPageRestangles.Size = new Size(792, 417);
            tabPageRestangles.TabIndex = 3;
            tabPageRestangles.Text = "Restangles";
            tabPageRestangles.UseVisualStyleBackColor = true;
            tabPageRestangles.Click += tabPageRestangles_Click;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(19, 365);
            label22.Name = "label22";
            label22.Size = new Size(57, 20);
            label22.TabIndex = 9;
            label22.Text = "Heigth:";
            // 
            // textWidth
            // 
            this.textWidth.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.textWidth.Location = new Point(94, 329);
            this.textWidth.Name = "textWidth";
            this.textWidth.Size = new Size(78, 27);
            this.textWidth.TabIndex = 8;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(6, 329);
            label21.Name = "label21";
            label21.Size = new Size(52, 20);
            label21.TabIndex = 7;
            label21.Text = "Width:";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(19, 300);
            label20.Name = "label20";
            label20.Size = new Size(20, 20);
            label20.TabIndex = 6;
            label20.Text = "Y:";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(19, 262);
            label19.Name = "label19";
            label19.Size = new Size(21, 20);
            label19.TabIndex = 5;
            label19.Text = "X:";
            // 
            // textHeigth
            // 
            this.textHeigth.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.textHeigth.Location = new Point(94, 362);
            this.textHeigth.Name = "textHeigth";
            this.textHeigth.Size = new Size(131, 27);
            this.textHeigth.TabIndex = 4;
            // 
            // textY
            // 
            this.textY.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.textY.Location = new Point(79, 295);
            this.textY.Name = "textY";
            this.textY.Size = new Size(113, 27);
            this.textY.TabIndex = 3;
            // 
            // textX
            // 
            this.textX.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.textX.Location = new Point(91, 262);
            this.textX.Name = "textX";
            this.textX.Size = new Size(81, 27);
            this.textX.TabIndex = 2;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(19, 227);
            label18.Name = "label18";
            label18.Size = new Size(25, 20);
            label18.TabIndex = 0;
            label18.Text = "Id:";
            // 
            // textBoxId
            // 
            textBoxId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxId.Location = new Point(50, 224);
            textBoxId.Name = "textBoxId";
            textBoxId.ReadOnly = true;
            textBoxId.Size = new Size(154, 27);
            textBoxId.TabIndex = 1;
            // 
            // panelRectangleInfo
            // 
            panelRectangleInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panelRectangleInfo.BorderStyle = BorderStyle.FixedSingle;
            panelRectangleInfo.Location = new Point(367, 6);
            panelRectangleInfo.Name = "panelRectangleInfo";
            panelRectangleInfo.Size = new Size(422, 405);
            panelRectangleInfo.TabIndex = 1;
            // 
            // listBoxRec
            // 
            listBoxRec.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            listBoxRec.FormattingEnabled = true;
            listBoxRec.Location = new Point(8, 15);
            listBoxRec.Name = "listBoxRec";
            listBoxRec.Size = new Size(137, 84);
            listBoxRec.TabIndex = 0;
            // 
            // buttonAdd
            // 
            buttonAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonAdd.FlatStyle = FlatStyle.Flat;
            buttonAdd.Location = new Point(285, 101);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(59, 26);
            buttonAdd.TabIndex = 10;
            buttonAdd.Text = "Add";
            buttonAdd.TextAlign = ContentAlignment.MiddleLeft;
            buttonAdd.UseVisualStyleBackColor = true;
            // 
            // buttonRemove
            // 
            buttonRemove.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonRemove.FlatStyle = FlatStyle.Flat;
            buttonRemove.Location = new Point(285, 162);
            buttonRemove.Name = "buttonRemove";
            buttonRemove.Size = new Size(76, 38);
            buttonRemove.TabIndex = 11;
            buttonRemove.Text = "Remove";
            buttonRemove.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "MainForm";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            tabPage1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPageRestangles.ResumeLayout(false);
            tabPageRestangles.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private GroupBox groupBox1;
        private TextBox textBoxColor;
        private TextBox textBoxWidth;
        private TextBox textBoxLength;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button buttonFind;
        private ListBox listBoxRectangles;
        private TabPage tabPage2;
        private TextBox textBoxRating;
        private TextBox textBox4;
        private TextBox textBoxMovieYear;
        private TextBox textBoxMovieDuration;
        private TextBox textBoxMovieTitle;
        private ListBox listBoxMovies;
        private Button buttonFindMovie;
        private TextBox textBoxGenre;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox textBox5;
        private Label label8;
        private TabPage tabPage3;
        private GroupBox groupBox2;
        private TextBox IntValueTextBox;
        private ListBox ValuesListBox;
        private ListBox EnumsListBox;
        private Label label11;
        private Label label10;
        private Label label9;
        private GroupBox groupBox3;
        private TextBox WeekdayResultTextBox;
        private TextBox WeekdayInputTextBox;
        private Label label12;
        private GroupBox groupBox4;
        private ComboBox SeasonComboBox;
        private Label label13;
        private Button ParseWeekdayButton;
        private Button SeasonGoButton;
        private Label label14;
        private TextBox textBoxCenterY;
        private TextBox textBoxCenterX;
        private Label label16;
        private Label label15;
        private TextBox textBoxRectangleId;
        private Label label17;
        private TabPage tabPageRestangles;
        private ListBox listBoxRec;
        private Label label21;
        private Label label20;
        private Label label19;
        private TextBox textBox3;
        private TextBox textBox2;
        private Label label18;
        private TextBox textBoxId;
        private Panel panelRectangleInfo;
        private Label label22;
        private Button buttonRemove;
        private Button buttonAdd;
    }
}
