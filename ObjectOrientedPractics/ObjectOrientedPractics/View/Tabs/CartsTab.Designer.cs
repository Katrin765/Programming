namespace ObjectOrientedPractics.View.Tabs
{
    partial class CartsTab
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
            ItemsListBox = new ListBox();
            AddToCartButton = new Button();
            label1 = new Label();
            CustomersComboBox = new ComboBox();
            CartListBox = new ListBox();
            AmountLabel = new Label();
            CreateOrderButton = new Button();
            RemoveItemButton = new Button();
            ClearCartButton = new Button();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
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
            panel1.Controls.Add(label1);
            panel1.Controls.Add(AddToCartButton);
            panel1.Controls.Add(ItemsListBox);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(314, 594);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(ClearCartButton);
            panel2.Controls.Add(RemoveItemButton);
            panel2.Controls.Add(CreateOrderButton);
            panel2.Controls.Add(AmountLabel);
            panel2.Controls.Add(CartListBox);
            panel2.Controls.Add(CustomersComboBox);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(323, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(474, 594);
            panel2.TabIndex = 1;
            // 
            // ItemsListBox
            // 
            ItemsListBox.FormattingEnabled = true;
            ItemsListBox.Location = new Point(3, 55);
            ItemsListBox.Name = "ItemsListBox";
            ItemsListBox.Size = new Size(308, 484);
            ItemsListBox.TabIndex = 0;
            // 
            // AddToCartButton
            // 
            AddToCartButton.Location = new Point(3, 545);
            AddToCartButton.Name = "AddToCartButton";
            AddToCartButton.Size = new Size(136, 34);
            AddToCartButton.TabIndex = 1;
            AddToCartButton.Text = "Add To Cart";
            AddToCartButton.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 27);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 2;
            label1.Text = "label1";
            // 
            // CustomersComboBox
            // 
            CustomersComboBox.FormattingEnabled = true;
            CustomersComboBox.Location = new Point(151, 38);
            CustomersComboBox.Name = "CustomersComboBox";
            CustomersComboBox.Size = new Size(302, 28);
            CustomersComboBox.TabIndex = 0;
            // 
            // CartListBox
            // 
            CartListBox.FormattingEnabled = true;
            CartListBox.Location = new Point(3, 172);
            CartListBox.Name = "CartListBox";
            CartListBox.Size = new Size(456, 244);
            CartListBox.TabIndex = 1;
            // 
            // AmountLabel
            // 
            AmountLabel.AutoSize = true;
            AmountLabel.Location = new Point(272, 446);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(50, 20);
            AmountLabel.TabIndex = 2;
            AmountLabel.Text = "label2";
            // 
            // CreateOrderButton
            // 
            CreateOrderButton.Location = new Point(33, 460);
            CreateOrderButton.Name = "CreateOrderButton";
            CreateOrderButton.Size = new Size(107, 47);
            CreateOrderButton.TabIndex = 3;
            CreateOrderButton.Text = "Create Order";
            CreateOrderButton.UseVisualStyleBackColor = true;
            // 
            // RemoveItemButton
            // 
            RemoveItemButton.Location = new Point(185, 475);
            RemoveItemButton.Name = "RemoveItemButton";
            RemoveItemButton.Size = new Size(103, 49);
            RemoveItemButton.TabIndex = 4;
            RemoveItemButton.Text = "Remove Item";
            RemoveItemButton.UseVisualStyleBackColor = true;
            // 
            // ClearCartButton
            // 
            ClearCartButton.Location = new Point(324, 486);
            ClearCartButton.Name = "ClearCartButton";
            ClearCartButton.Size = new Size(115, 42);
            ClearCartButton.TabIndex = 5;
            ClearCartButton.Text = "Clear Cart";
            ClearCartButton.UseVisualStyleBackColor = true;
            // 
            // CartsTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "CartsTab";
            Size = new Size(800, 600);
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private Panel panel2;
        private ListBox ItemsListBox;
        private Button AddToCartButton;
        private Label label1;
        private ComboBox CustomersComboBox;
        private ListBox CartListBox;
        private Label AmountLabel;
        private Button CreateOrderButton;
        private Button RemoveItemButton;
        private Button ClearCartButton;
    }
}
