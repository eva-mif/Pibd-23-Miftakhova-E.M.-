namespace RentalApp
{
    partial class FormRental
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            comboBoxClient = new ComboBox();
            comboBoxEmployee = new ComboBox();
            dateTimePickerRental = new DateTimePicker();
            buttonSave = new Button();
            buttonCancel = new Button();
            comboBoxMediaProduct = new ComboBox();
            numericUpDownQuantity = new NumericUpDown();
            buttonAddItem = new Button();
            dataGridViewItems = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewItems).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 21);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 0;
            label1.Text = "Клиент:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 57);
            label2.Name = "label2";
            label2.Size = new Size(85, 20);
            label2.TabIndex = 1;
            label2.Text = "Сотрудник:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 96);
            label3.Name = "label3";
            label3.Size = new Size(104, 20);
            label3.TabIndex = 2;
            label3.Text = "Дата проката:";
            // 
            // comboBoxClient
            // 
            comboBoxClient.FormattingEnabled = true;
            comboBoxClient.Location = new Point(157, 25);
            comboBoxClient.Name = "comboBoxClient";
            comboBoxClient.Size = new Size(151, 28);
            comboBoxClient.TabIndex = 3;
            // 
            // comboBoxEmployee
            // 
            comboBoxEmployee.FormattingEnabled = true;
            comboBoxEmployee.Location = new Point(157, 59);
            comboBoxEmployee.Name = "comboBoxEmployee";
            comboBoxEmployee.Size = new Size(151, 28);
            comboBoxEmployee.TabIndex = 4;
            // 
            // dateTimePickerRental
            // 
            dateTimePickerRental.Location = new Point(157, 96);
            dateTimePickerRental.Name = "dateTimePickerRental";
            dateTimePickerRental.Size = new Size(250, 27);
            dateTimePickerRental.TabIndex = 5;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(83, 155);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(94, 29);
            buttonSave.TabIndex = 6;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(238, 155);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(94, 29);
            buttonCancel.TabIndex = 7;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // comboBoxMediaProduct
            // 
            comboBoxMediaProduct.FormattingEnabled = true;
            comboBoxMediaProduct.Location = new Point(52, 254);
            comboBoxMediaProduct.Name = "comboBoxMediaProduct";
            comboBoxMediaProduct.Size = new Size(151, 28);
            comboBoxMediaProduct.TabIndex = 8;
            // 
            // numericUpDownQuantity
            // 
            numericUpDownQuantity.Location = new Point(53, 297);
            numericUpDownQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownQuantity.Name = "numericUpDownQuantity";
            numericUpDownQuantity.Size = new Size(150, 27);
            numericUpDownQuantity.TabIndex = 9;
            numericUpDownQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // buttonAddItem
            // 
            buttonAddItem.Location = new Point(53, 370);
            buttonAddItem.Name = "buttonAddItem";
            buttonAddItem.Size = new Size(124, 29);
            buttonAddItem.TabIndex = 10;
            buttonAddItem.Text = "Добавить диск";
            buttonAddItem.UseVisualStyleBackColor = true;
            buttonAddItem.Click += buttonAddItem_Click;
            // 
            // dataGridViewItems
            // 
            dataGridViewItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewItems.Location = new Point(223, 254);
            dataGridViewItems.Name = "dataGridViewItems";
            dataGridViewItems.RowHeadersWidth = 51;
            dataGridViewItems.Size = new Size(518, 188);
            dataGridViewItems.TabIndex = 11;
            // 
            // FormRental
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewItems);
            Controls.Add(buttonAddItem);
            Controls.Add(numericUpDownQuantity);
            Controls.Add(comboBoxMediaProduct);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(dateTimePickerRental);
            Controls.Add(comboBoxEmployee);
            Controls.Add(comboBoxClient);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormRental";
            Text = "Новый прокат";
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox comboBoxClient;
        private ComboBox comboBoxEmployee;
        private DateTimePicker dateTimePickerRental;
        private Button buttonSave;
        private Button buttonCancel;
        private ComboBox comboBoxMediaProduct;
        private NumericUpDown numericUpDownQuantity;
        private Button buttonAddItem;
        private DataGridView dataGridViewItems;
    }
}