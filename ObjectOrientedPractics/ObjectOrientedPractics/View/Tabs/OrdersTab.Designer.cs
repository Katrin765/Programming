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
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            label1 = new Label();
            OrdersDataGridView = new DataGridView();
            IdColumn = new DataGridViewTextBoxColumn();
            DateColumn = new DataGridViewTextBoxColumn();
            StatusColumn = new DataGridViewTextBoxColumn();
            CustomerColumn = new DataGridViewTextBoxColumn();
            AddressColumn = new DataGridViewTextBoxColumn();
            AmountColumn = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            PriorityPanel = new Panel();
            TotalLabel = new Label();
            label10 = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            PanelPriority = new Panel();
            label9 = new Label();
            label8 = new Label();
            DeliveryTimeComboBox = new ComboBox();
            panel2 = new Panel();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            CreatedTextBox = new TextBox();
            label5 = new Label();
            IdTextBox = new TextBox();
            StatusComboBox = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            AmountLabel = new Label();
            OrderItemsListBox = new ListBox();
            OrderAddressControl = new ObjectOrientedPractics.View.Controls.AddressControl();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)OrdersDataGridView).BeginInit();
            PriorityPanel.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            PanelPriority.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(PriorityPanel, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(800, 600);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(OrdersDataGridView);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(314, 594);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(12, 12);
            label1.Name = "label1";
            label1.Size = new Size(56, 20);
            label1.TabIndex = 1;
            label1.Text = "Orders";
            // 
            // OrdersDataGridView
            // 
            OrdersDataGridView.AllowUserToAddRows = false;
            OrdersDataGridView.AllowUserToDeleteRows = false;
            OrdersDataGridView.AllowUserToResizeRows = false;
            OrdersDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            OrdersDataGridView.Columns.AddRange(new DataGridViewColumn[] { IdColumn, DateColumn, StatusColumn, CustomerColumn, AddressColumn, AmountColumn, Column1 });
            OrdersDataGridView.Location = new Point(3, 35);
            OrdersDataGridView.MultiSelect = false;
            OrdersDataGridView.Name = "OrdersDataGridView";
            OrdersDataGridView.ReadOnly = true;
            OrdersDataGridView.RowHeadersWidth = 51;
            OrdersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            OrdersDataGridView.Size = new Size(308, 556);
            OrdersDataGridView.TabIndex = 0;
            // 
            // IdColumn
            // 
            IdColumn.HeaderText = "Id";
            IdColumn.MinimumWidth = 6;
            IdColumn.Name = "IdColumn";
            IdColumn.ReadOnly = true;
            IdColumn.Width = 125;
            // 
            // DateColumn
            // 
            DateColumn.HeaderText = "Created";
            DateColumn.MinimumWidth = 6;
            DateColumn.Name = "DateColumn";
            DateColumn.ReadOnly = true;
            DateColumn.Width = 125;
            // 
            // StatusColumn
            // 
            StatusColumn.HeaderText = "Order Status";
            StatusColumn.MinimumWidth = 6;
            StatusColumn.Name = "StatusColumn";
            StatusColumn.ReadOnly = true;
            StatusColumn.Width = 125;
            // 
            // CustomerColumn
            // 
            CustomerColumn.HeaderText = "Customer Full Name";
            CustomerColumn.MinimumWidth = 6;
            CustomerColumn.Name = "CustomerColumn";
            CustomerColumn.ReadOnly = true;
            CustomerColumn.Width = 125;
            // 
            // AddressColumn
            // 
            AddressColumn.HeaderText = "Address";
            AddressColumn.MinimumWidth = 6;
            AddressColumn.Name = "AddressColumn";
            AddressColumn.ReadOnly = true;
            AddressColumn.Width = 125;
            // 
            // AmountColumn
            // 
            AmountColumn.HeaderText = "Amount";
            AmountColumn.MinimumWidth = 6;
            AmountColumn.Name = "AmountColumn";
            AmountColumn.ReadOnly = true;
            AmountColumn.Width = 125;
            // 
            // Column1
            // 
            Column1.HeaderText = "Total";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 125;
            // 
            // PriorityPanel
            // 
            PriorityPanel.Controls.Add(TotalLabel);
            PriorityPanel.Controls.Add(label10);
            PriorityPanel.Controls.Add(tableLayoutPanel2);
            PriorityPanel.Controls.Add(label7);
            PriorityPanel.Controls.Add(label6);
            PriorityPanel.Controls.Add(AmountLabel);
            PriorityPanel.Controls.Add(OrderItemsListBox);
            PriorityPanel.Controls.Add(OrderAddressControl);
            PriorityPanel.Dock = DockStyle.Fill;
            PriorityPanel.Location = new Point(323, 3);
            PriorityPanel.Name = "PriorityPanel";
            PriorityPanel.Size = new Size(474, 594);
            PriorityPanel.TabIndex = 1;
            // 
            // TotalLabel
            // 
            TotalLabel.AutoSize = true;
            TotalLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            TotalLabel.Location = new Point(378, 541);
            TotalLabel.Name = "TotalLabel";
            TotalLabel.Size = new Size(60, 20);
            TotalLabel.TabIndex = 14;
            TotalLabel.Text = "label11";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label10.Location = new Point(378, 521);
            label10.Name = "label10";
            label10.Size = new Size(48, 20);
            label10.TabIndex = 13;
            label10.Text = "Total:";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(PanelPriority, 1, 0);
            tableLayoutPanel2.Controls.Add(panel2, 0, 0);
            tableLayoutPanel2.Location = new Point(-21, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(495, 149);
            tableLayoutPanel2.TabIndex = 12;
            // 
            // PanelPriority
            // 
            PanelPriority.Controls.Add(label9);
            PanelPriority.Controls.Add(label8);
            PanelPriority.Controls.Add(DeliveryTimeComboBox);
            PanelPriority.Location = new Point(250, 3);
            PanelPriority.Name = "PanelPriority";
            PanelPriority.Size = new Size(242, 143);
            PanelPriority.TabIndex = 15;
            PanelPriority.Visible = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label9.Location = new Point(3, 6);
            label9.Name = "label9";
            label9.Size = new Size(120, 20);
            label9.TabIndex = 14;
            label9.Text = "Priority Options";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(11, 40);
            label8.Name = "label8";
            label8.Size = new Size(103, 20);
            label8.TabIndex = 12;
            label8.Text = "Delivery Time:";
            // 
            // DeliveryTimeComboBox
            // 
            DeliveryTimeComboBox.FormattingEnabled = true;
            DeliveryTimeComboBox.Location = new Point(120, 37);
            DeliveryTimeComboBox.Name = "DeliveryTimeComboBox";
            DeliveryTimeComboBox.Size = new Size(119, 28);
            DeliveryTimeComboBox.TabIndex = 13;
            // 
            // panel2
            // 
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(CreatedTextBox);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(IdTextBox);
            panel2.Controls.Add(StatusComboBox);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(241, 143);
            panel2.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.Location = new Point(15, 0);
            label2.Name = "label2";
            label2.Size = new Size(111, 20);
            label2.TabIndex = 6;
            label2.Text = "Selected Order";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 20);
            label3.Name = "label3";
            label3.Size = new Size(27, 20);
            label3.TabIndex = 7;
            label3.Text = "ID:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 52);
            label4.Name = "label4";
            label4.Size = new Size(64, 20);
            label4.TabIndex = 8;
            label4.Text = "Created:";
            // 
            // CreatedTextBox
            // 
            CreatedTextBox.Location = new Point(91, 52);
            CreatedTextBox.Name = "CreatedTextBox";
            CreatedTextBox.Size = new Size(139, 27);
            CreatedTextBox.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 86);
            label5.Name = "label5";
            label5.Size = new Size(52, 20);
            label5.TabIndex = 9;
            label5.Text = "Status:";
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(91, 19);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.Size = new Size(139, 27);
            IdTextBox.TabIndex = 0;
            // 
            // StatusComboBox
            // 
            StatusComboBox.FormattingEnabled = true;
            StatusComboBox.Location = new Point(91, 83);
            StatusComboBox.Name = "StatusComboBox";
            StatusComboBox.Size = new Size(139, 28);
            StatusComboBox.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label7.Location = new Point(281, 521);
            label7.Name = "label7";
            label7.Size = new Size(71, 20);
            label7.TabIndex = 11;
            label7.Text = "Amount:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label6.Location = new Point(-3, 361);
            label6.Name = "label6";
            label6.Size = new Size(93, 20);
            label6.TabIndex = 10;
            label6.Text = "Order Items";
            // 
            // AmountLabel
            // 
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountLabel.Location = new Point(281, 541);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(71, 20);
            AmountLabel.TabIndex = 4;
            AmountLabel.Text = "Amount:";
            // 
            // OrderItemsListBox
            // 
            OrderItemsListBox.FormattingEnabled = true;
            OrderItemsListBox.Location = new Point(3, 394);
            OrderItemsListBox.Name = "OrderItemsListBox";
            OrderItemsListBox.Size = new Size(468, 124);
            OrderItemsListBox.TabIndex = 3;
            // 
            // OrderAddressControl
            // 
            OrderAddressControl.Location = new Point(-18, 158);
            OrderAddressControl.Name = "OrderAddressControl";
            OrderAddressControl.Size = new Size(489, 214);
            OrderAddressControl.TabIndex = 2;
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
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)OrdersDataGridView).EndInit();
            PriorityPanel.ResumeLayout(false);
            PriorityPanel.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            PanelPriority.ResumeLayout(false);
            PanelPriority.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private DataGridView OrdersDataGridView;
        private TextBox IdTextBox;
        private ComboBox StatusComboBox;
        private Controls.AddressControl OrderAddressControl;
        private ListBox OrderItemsListBox;
        private Label AmountLabel;
        private TextBox CreatedTextBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private DataGridViewTextBoxColumn IdColumn;
        private DataGridViewTextBoxColumn DateColumn;
        private DataGridViewTextBoxColumn StatusColumn;
        private DataGridViewTextBoxColumn CustomerColumn;
        private DataGridViewTextBoxColumn AddressColumn;
        private DataGridViewTextBoxColumn AmountColumn;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel panel2;
        private Panel PanelPriority;
        private Label label8;
        private ComboBox DeliveryTimeComboBox;
        private Label label9;

        // ИСПРАВЛЕНО: Добавлена недостающая переменная
        private Panel PriorityPanel;
        private DataGridViewTextBoxColumn Column1;
        private Label TotalLabel;
        private Label label10;
    }
}