namespace ObjectOrientedPractics.View.Tabs
{
    partial class OrdersTab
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
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            panel2 = new Panel();
            OrdersDataGridView = new DataGridView();
            IdTextBox = new TextBox();
            StatusComboBox = new ComboBox();
            OrderAddressControl = new ObjectOrientedPractics.View.Controls.AddressControl();
            OrderItemsListBox = new ListBox();
            AmountLabel = new Label();
            CreatedTextBox = new TextBox();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)OrdersDataGridView).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(panel2, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(800, 600);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(OrdersDataGridView);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(394, 594);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(CreatedTextBox);
            panel2.Controls.Add(AmountLabel);
            panel2.Controls.Add(OrderItemsListBox);
            panel2.Controls.Add(OrderAddressControl);
            panel2.Controls.Add(StatusComboBox);
            panel2.Controls.Add(IdTextBox);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(403, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(394, 594);
            panel2.TabIndex = 1;
            // 
            // OrdersDataGridView
            // 
            OrdersDataGridView.AllowUserToAddRows = false;
            OrdersDataGridView.AllowUserToDeleteRows = false;
            OrdersDataGridView.AllowUserToResizeRows = false;
            OrdersDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            OrdersDataGridView.Location = new Point(3, 77);
            OrdersDataGridView.MultiSelect = false;
            OrdersDataGridView.Name = "OrdersDataGridView";
            OrdersDataGridView.ReadOnly = true;
            OrdersDataGridView.RowHeadersWidth = 51;
            OrdersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            OrdersDataGridView.Size = new Size(388, 514);
            OrdersDataGridView.TabIndex = 0;
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(96, 25);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.Size = new Size(62, 27);
            IdTextBox.TabIndex = 0;
            // 
            // StatusComboBox
            // 
            StatusComboBox.FormattingEnabled = true;
            StatusComboBox.Location = new Point(104, 68);
            StatusComboBox.Name = "StatusComboBox";
            StatusComboBox.Size = new Size(139, 28);
            StatusComboBox.TabIndex = 1;
            // 
            // OrderAddressControl
            // 
            OrderAddressControl.Location = new Point(-71, 187);
            OrderAddressControl.Name = "OrderAddressControl";
            OrderAddressControl.Size = new Size(468, 225);
            OrderAddressControl.TabIndex = 2;
            // 
            // OrderItemsListBox
            // 
            OrderItemsListBox.FormattingEnabled = true;
            OrderItemsListBox.Location = new Point(19, 434);
            OrderItemsListBox.Name = "OrderItemsListBox";
            OrderItemsListBox.Size = new Size(343, 64);
            OrderItemsListBox.TabIndex = 3;
            // 
            // AmountLabel
            // 
            AmountLabel.AutoSize = true;
            AmountLabel.Location = new Point(156, 531);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(50, 20);
            AmountLabel.TabIndex = 4;
            AmountLabel.Text = "label1";
            // 
            // CreatedTextBox
            // 
            CreatedTextBox.Location = new Point(104, 111);
            CreatedTextBox.Name = "CreatedTextBox";
            CreatedTextBox.Size = new Size(113, 27);
            CreatedTextBox.TabIndex = 5;
            // 
            // OrdersTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "OrdersTab";
            Size = new Size(800, 600);
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)OrdersDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private Panel panel2;
        private DataGridView OrdersDataGridView;
        private TextBox IdTextBox;
        private ComboBox StatusComboBox;
        private Controls.AddressControl OrderAddressControl;
        private ListBox OrderItemsListBox;
        private Label AmountLabel;
        private TextBox CreatedTextBox;
    }
}
