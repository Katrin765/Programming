namespace ObjectOrientedPractics.View.Tabs
{
    partial class PriorityOrdersTab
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
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            CreatedTextBox = new TextBox();
            AmountLabel = new Label();
            OrderItemsListBox = new ListBox();
            OrderAddressControl = new ObjectOrientedPractics.View.Controls.AddressControl();
            StatusComboBox = new ComboBox();
            IdTextBox = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel2 = new Panel();
            ClearOrderButton = new Button();
            RemoveItemButton = new Button();
            AddItemButton = new Button();
            label9 = new Label();
            label8 = new Label();
            DeliveryTimeComboBox = new ComboBox();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label7.Location = new Point(397, 527);
            label7.Name = "label7";
            label7.Size = new Size(71, 20);
            label7.TabIndex = 11;
            label7.Text = "Amount:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label6.Location = new Point(3, 368);
            label6.Name = "label6";
            label6.Size = new Size(93, 20);
            label6.TabIndex = 10;
            label6.Text = "Order Items";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(3, 102);
            label5.Name = "label5";
            label5.Size = new Size(52, 20);
            label5.TabIndex = 9;
            label5.Text = "Status:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(3, 66);
            label4.Name = "label4";
            label4.Size = new Size(64, 20);
            label4.TabIndex = 8;
            label4.Text = "Created:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 35);
            label3.Name = "label3";
            label3.Size = new Size(27, 20);
            label3.TabIndex = 7;
            label3.Text = "ID:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.Location = new Point(3, 12);
            label2.Name = "label2";
            label2.Size = new Size(111, 20);
            label2.TabIndex = 6;
            label2.Text = "Selected Order";
            // 
            // CreatedTextBox
            // 
            CreatedTextBox.Location = new Point(73, 66);
            CreatedTextBox.Name = "CreatedTextBox";
            CreatedTextBox.ReadOnly = true;
            CreatedTextBox.Size = new Size(139, 27);
            CreatedTextBox.TabIndex = 5;
            // 
            // AmountLabel
            // 
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountLabel.Location = new Point(400, 547);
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
            OrderAddressControl.Location = new Point(-19, 133);
            OrderAddressControl.Name = "OrderAddressControl";
            OrderAddressControl.Size = new Size(713, 232);
            OrderAddressControl.TabIndex = 2;
            // 
            // StatusComboBox
            // 
            StatusComboBox.FormattingEnabled = true;
            StatusComboBox.Location = new Point(73, 99);
            StatusComboBox.Name = "StatusComboBox";
            StatusComboBox.Size = new Size(139, 28);
            StatusComboBox.TabIndex = 1;
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(73, 35);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.ReadOnly = true;
            IdTextBox.Size = new Size(139, 27);
            IdTextBox.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Controls.Add(panel2, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(800, 600);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Controls.Add(ClearOrderButton);
            panel2.Controls.Add(RemoveItemButton);
            panel2.Controls.Add(AddItemButton);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(DeliveryTimeComboBox);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(CreatedTextBox);
            panel2.Controls.Add(AmountLabel);
            panel2.Controls.Add(OrderItemsListBox);
            panel2.Controls.Add(OrderAddressControl);
            panel2.Controls.Add(StatusComboBox);
            panel2.Controls.Add(IdTextBox);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(794, 594);
            panel2.TabIndex = 1;
            // 
            // ClearOrderButton
            // 
            ClearOrderButton.Location = new Point(306, 560);
            ClearOrderButton.Name = "ClearOrderButton";
            ClearOrderButton.Size = new Size(94, 29);
            ClearOrderButton.TabIndex = 17;
            ClearOrderButton.Text = "Clear Order";
            ClearOrderButton.UseVisualStyleBackColor = true;
            ClearOrderButton.Click += ClearOrderButton_Click;
            // 
            // RemoveItemButton
            // 
            RemoveItemButton.Location = new Point(172, 560);
            RemoveItemButton.Name = "RemoveItemButton";
            RemoveItemButton.Size = new Size(114, 29);
            RemoveItemButton.TabIndex = 16;
            RemoveItemButton.Text = "Remove Item";
            RemoveItemButton.UseVisualStyleBackColor = true;
            RemoveItemButton.Click += RemoveItemButton_Click;
            // 
            // AddItemButton
            // 
            AddItemButton.Location = new Point(16, 560);
            AddItemButton.Name = "AddItemButton";
            AddItemButton.Size = new Size(98, 29);
            AddItemButton.TabIndex = 15;
            AddItemButton.Text = "Add Item";
            AddItemButton.UseVisualStyleBackColor = true;
            AddItemButton.Click += AddItemButton_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label9.Location = new Point(320, 17);
            label9.Name = "label9";
            label9.Size = new Size(120, 20);
            label9.TabIndex = 14;
            label9.Text = "Priority Options";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(320, 61);
            label8.Name = "label8";
            label8.Size = new Size(103, 20);
            label8.TabIndex = 13;
            label8.Text = "Delivery Time:";
            // 
            // DeliveryTimeComboBox
            // 
            DeliveryTimeComboBox.FormattingEnabled = true;
            DeliveryTimeComboBox.Location = new Point(429, 61);
            DeliveryTimeComboBox.Name = "DeliveryTimeComboBox";
            DeliveryTimeComboBox.Size = new Size(148, 28);
            DeliveryTimeComboBox.TabIndex = 12;
            // 
            // PriorityOrdersTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "PriorityOrdersTab";
            Size = new Size(800, 600);
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox CreatedTextBox;
        private Label AmountLabel;
        private ListBox OrderItemsListBox;
        private Controls.AddressControl OrderAddressControl;
        private ComboBox StatusComboBox;
        private TextBox IdTextBox;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel2;
        private ComboBox DeliveryTimeComboBox;
        private Label label8;
        private Label label9;
        private Button AddItemButton;
        private Button RemoveItemButton;
        private Button ClearOrderButton;
    }
}
