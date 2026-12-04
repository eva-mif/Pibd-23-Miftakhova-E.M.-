namespace RentalApp
{
    partial class FormMediaProductReport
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
            comboBoxMediaProduct = new ComboBox();
            dateTimePickerStart = new DateTimePicker();
            dateTimePickerEnd = new DateTimePicker();
            textBoxFilePath = new TextBox();
            buttonSelectFile = new Button();
            buttonCreate = new Button();
            SuspendLayout();
            // 
            // comboBoxMediaProduct
            // 
            comboBoxMediaProduct.FormattingEnabled = true;
            comboBoxMediaProduct.Location = new Point(64, 29);
            comboBoxMediaProduct.Name = "comboBoxMediaProduct";
            comboBoxMediaProduct.Size = new Size(151, 28);
            comboBoxMediaProduct.TabIndex = 0;
            // 
            // dateTimePickerStart
            // 
            dateTimePickerStart.Location = new Point(64, 72);
            dateTimePickerStart.Name = "dateTimePickerStart";
            dateTimePickerStart.Size = new Size(250, 27);
            dateTimePickerStart.TabIndex = 1;
            // 
            // dateTimePickerEnd
            // 
            dateTimePickerEnd.Location = new Point(65, 107);
            dateTimePickerEnd.Name = "dateTimePickerEnd";
            dateTimePickerEnd.Size = new Size(250, 27);
            dateTimePickerEnd.TabIndex = 2;
            // 
            // textBoxFilePath
            // 
            textBoxFilePath.Location = new Point(66, 150);
            textBoxFilePath.Name = "textBoxFilePath";
            textBoxFilePath.Size = new Size(125, 27);
            textBoxFilePath.TabIndex = 3;
            // 
            // buttonSelectFile
            // 
            buttonSelectFile.Location = new Point(64, 195);
            buttonSelectFile.Name = "buttonSelectFile";
            buttonSelectFile.Size = new Size(127, 29);
            buttonSelectFile.TabIndex = 4;
            buttonSelectFile.Text = "Выбрать файл…";
            buttonSelectFile.UseVisualStyleBackColor = true;
            buttonSelectFile.Click += buttonSelectFile_Click;
            // 
            // buttonCreate
            // 
            buttonCreate.Location = new Point(64, 239);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(165, 29);
            buttonCreate.TabIndex = 5;
            buttonCreate.Text = "Сформировать отчёт";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += buttonCreate_Click;
            // 
            // FormMediaProductReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonCreate);
            Controls.Add(buttonSelectFile);
            Controls.Add(textBoxFilePath);
            Controls.Add(dateTimePickerEnd);
            Controls.Add(dateTimePickerStart);
            Controls.Add(comboBoxMediaProduct);
            Name = "FormMediaProductReport";
            Text = "FormMediaProductReport";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxMediaProduct;
        private DateTimePicker dateTimePickerStart;
        private DateTimePicker dateTimePickerEnd;
        private TextBox textBoxFilePath;
        private Button buttonSelectFile;
        private Button buttonCreate;
    }
}