namespace RentalApp
{
    partial class FormMediaProductChartReport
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
            dateTimePicker = new DateTimePicker();
            buttonSelectFile = new Button();
            labelFileName = new Label();
            buttonCreate = new Button();
            SuspendLayout();
            // 
            // dateTimePicker
            // 
            dateTimePicker.Location = new Point(33, 23);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(250, 27);
            dateTimePicker.TabIndex = 0;
            // 
            // buttonSelectFile
            // 
            buttonSelectFile.Location = new Point(35, 67);
            buttonSelectFile.Name = "buttonSelectFile";
            buttonSelectFile.Size = new Size(142, 29);
            buttonSelectFile.TabIndex = 1;
            buttonSelectFile.Text = "Выбрать файл…";
            buttonSelectFile.UseVisualStyleBackColor = true;
            buttonSelectFile.Click += buttonSelectFile_Click;
            // 
            // labelFileName
            // 
            labelFileName.AutoSize = true;
            labelFileName.Location = new Point(35, 113);
            labelFileName.Name = "labelFileName";
            labelFileName.Size = new Size(124, 20);
            labelFileName.TabIndex = 2;
            labelFileName.Text = "Файл не выбран";
            // 
            // buttonCreate
            // 
            buttonCreate.Location = new Point(35, 147);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(169, 29);
            buttonCreate.TabIndex = 3;
            buttonCreate.Text = "Сформировать отчёт";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += buttonCreate_Click;
            // 
            // FormMediaProductChartReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonCreate);
            Controls.Add(labelFileName);
            Controls.Add(buttonSelectFile);
            Controls.Add(dateTimePicker);
            Name = "FormMediaProductChartReport";
            Text = "FormMediaProductChartReport";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dateTimePicker;
        private Button buttonSelectFile;
        private Label labelFileName;
        private Button buttonCreate;
    }
}