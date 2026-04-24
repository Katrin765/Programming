namespace Programming
{
    partial class RectanglesCollisionControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            buttonRemoveRec = new Button();
            textBoxID = new TextBox();
            label18 = new Label();
            textBoxHeightRec = new TextBox();
            textBoxWidthRec = new TextBox();
            textBoxYRec = new TextBox();
            textBoxXRec = new TextBox();
            buttonAddRec = new Button();
            label23 = new Label();
            label22 = new Label();
            label21 = new Label();
            label20 = new Label();
            label19 = new Label();
            panelCanvas = new Panel();
            listBoxRectangle = new ListBox();
            SuspendLayout();
            // 
            // buttonRemoveRec
            // 
            buttonRemoveRec.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            buttonRemoveRec.FlatStyle = FlatStyle.Flat;
            buttonRemoveRec.Location = new Point(291, 216);
            buttonRemoveRec.Name = "buttonRemoveRec";
            buttonRemoveRec.Size = new Size(80, 37);
            buttonRemoveRec.TabIndex = 33;
            buttonRemoveRec.Text = "Remove";
            buttonRemoveRec.UseVisualStyleBackColor = true;
            buttonRemoveRec.Click += ButtonRemoveRec_Click;
            // 
            // textBoxID
            // 
            textBoxID.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxID.Location = new Point(101, 275);
            textBoxID.Name = "textBoxID";
            textBoxID.ReadOnly = true;
            textBoxID.Size = new Size(82, 27);
            textBoxID.TabIndex = 32;
            // 
            // label18
            // 
            label18.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label18.AutoSize = true;
            label18.Location = new Point(33, 278);
            label18.Name = "label18";
            label18.Size = new Size(25, 20);
            label18.TabIndex = 31;
            label18.Text = "Id:";
            // 
            // textBoxHeightRec
            // 
            textBoxHeightRec.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxHeightRec.Location = new Point(123, 400);
            textBoxHeightRec.Name = "textBoxHeightRec";
            textBoxHeightRec.Size = new Size(105, 27);
            textBoxHeightRec.TabIndex = 30;
            textBoxHeightRec.TextAlign = HorizontalAlignment.Right;
            textBoxHeightRec.Click += TextBoxHeight_TextChanged;
            // 
            // textBoxWidthRec
            // 
            textBoxWidthRec.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxWidthRec.Location = new Point(89, 367);
            textBoxWidthRec.Name = "textBoxWidthRec";
            textBoxWidthRec.Size = new Size(76, 27);
            textBoxWidthRec.TabIndex = 29;
            textBoxWidthRec.TextAlign = HorizontalAlignment.Right;
            textBoxWidthRec.Click += TextBoxWidth_TextChanged;
            // 
            // textBoxYRec
            // 
            textBoxYRec.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxYRec.Location = new Point(92, 334);
            textBoxYRec.Name = "textBoxYRec";
            textBoxYRec.Size = new Size(87, 27);
            textBoxYRec.TabIndex = 28;
            textBoxYRec.TextAlign = HorizontalAlignment.Right;
            textBoxYRec.Click += TextBoxY_TextChanged;
            // 
            // textBoxXRec
            // 
            textBoxXRec.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxXRec.Location = new Point(92, 301);
            textBoxXRec.Name = "textBoxXRec";
            textBoxXRec.Size = new Size(78, 27);
            textBoxXRec.TabIndex = 27;
            textBoxXRec.TextAlign = HorizontalAlignment.Right;
            textBoxXRec.Click += TextBoxX_TextChanged;
            // 
            // buttonAddRec
            // 
            buttonAddRec.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            buttonAddRec.FlatStyle = FlatStyle.Flat;
            buttonAddRec.Location = new Point(231, 210);
            buttonAddRec.Name = "buttonAddRec";
            buttonAddRec.Size = new Size(54, 43);
            buttonAddRec.TabIndex = 26;
            buttonAddRec.Text = "Add";
            buttonAddRec.UseVisualStyleBackColor = true;
            buttonAddRec.Click += button1_Click;
            // 
            // label23
            // 
            label23.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label23.AutoSize = true;
            label23.Location = new Point(44, 233);
            label23.Name = "label23";
            label23.Size = new Size(139, 20);
            label23.TabIndex = 25;
            label23.Text = "Selected Rectangle:";
            // 
            // label22
            // 
            label22.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label22.AutoSize = true;
            label22.Location = new Point(44, 408);
            label22.Name = "label22";
            label22.Size = new Size(57, 20);
            label22.TabIndex = 24;
            label22.Text = "Heigth:";
            // 
            // label21
            // 
            label21.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label21.AutoSize = true;
            label21.Location = new Point(31, 375);
            label21.Name = "label21";
            label21.Size = new Size(52, 20);
            label21.TabIndex = 23;
            label21.Text = "Width:";
            // 
            // label20
            // 
            label20.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label20.AutoSize = true;
            label20.Location = new Point(44, 346);
            label20.Name = "label20";
            label20.Size = new Size(20, 20);
            label20.TabIndex = 22;
            label20.Text = "Y:";
            // 
            // label19
            // 
            label19.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label19.AutoSize = true;
            label19.Location = new Point(44, 308);
            label19.Name = "label19";
            label19.Size = new Size(21, 20);
            label19.TabIndex = 21;
            label19.Text = "X:";
            // 
            // panelCanvas
            // 
            panelCanvas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelCanvas.AutoScroll = true;
            panelCanvas.BackColor = Color.White;
            panelCanvas.BorderStyle = BorderStyle.FixedSingle;
            panelCanvas.Location = new Point(392, 52);
            panelCanvas.Name = "panelCanvas";
            panelCanvas.Size = new Size(422, 405);
            panelCanvas.TabIndex = 20;
            // 
            // listBoxRectangle
            // 
            listBoxRectangle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            listBoxRectangle.FormattingEnabled = true;
            listBoxRectangle.Location = new Point(33, 61);
            listBoxRectangle.Name = "listBoxRectangle";
            listBoxRectangle.Size = new Size(236, 124);
            listBoxRectangle.TabIndex = 19;
            listBoxRectangle.Click += ListBoxRectangle_SelectedIndexChanged;
            // 
            // RectanglesCollisionControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(buttonRemoveRec);
            Controls.Add(textBoxID);
            Controls.Add(label18);
            Controls.Add(textBoxHeightRec);
            Controls.Add(textBoxWidthRec);
            Controls.Add(textBoxYRec);
            Controls.Add(textBoxXRec);
            Controls.Add(buttonAddRec);
            Controls.Add(label23);
            Controls.Add(label22);
            Controls.Add(label21);
            Controls.Add(label20);
            Controls.Add(label19);
            Controls.Add(panelCanvas);
            Controls.Add(listBoxRectangle);
            Name = "RectanglesCollisionControl";
            Size = new Size(845, 509);
            Load += RectanglesCollisionControl_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonRemoveRec;
        private TextBox textBoxID;
        private Label label18;
        private TextBox textBoxHeightRec;
        private TextBox textBoxWidthRec;
        private TextBox textBoxYRec;
        private TextBox textBoxXRec;
        private Button buttonAddRec;
        private Label label23;
        private Label label22;
        private Label label21;
        private Label label20;
        private Label label19;
        private Panel panelCanvas;
        private ListBox listBoxRectangle;
    }
}
