namespace RentalApp
{
    partial class FormEmployee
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
            labelFirstName = new Label();
            labelLastName = new Label();
            labelPost = new Label();
            buttonSave = new Button();
            buttonCancel = new Button();
            comboBoxPost = new ComboBox();
            textBoxFirstName = new TextBox();
            textBoxLastName = new TextBox();
            SuspendLayout();
            // 
            // labelFirstName
            // 
            labelFirstName.AutoSize = true;
            labelFirstName.Location = new Point(42, 13);
            labelFirstName.Name = "labelFirstName";
            labelFirstName.Size = new Size(42, 20);
            labelFirstName.TabIndex = 0;
            labelFirstName.Text = "Имя:";
            // 
            // labelLastName
            // 
            labelLastName.AutoSize = true;
            labelLastName.Location = new Point(42, 52);
            labelLastName.Name = "labelLastName";
            labelLastName.Size = new Size(76, 20);
            labelLastName.TabIndex = 1;
            labelLastName.Text = "Фамилия:";
            // 
            // labelPost
            // 
            labelPost.AutoSize = true;
            labelPost.Location = new Point(42, 99);
            labelPost.Name = "labelPost";
            labelPost.Size = new Size(89, 20);
            labelPost.TabIndex = 2;
            labelPost.Text = "Должность:";
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(61, 149);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(94, 29);
            buttonSave.TabIndex = 3;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(174, 149);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(94, 29);
            buttonCancel.TabIndex = 4;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // comboBoxPost
            // 
            comboBoxPost.FormattingEnabled = true;
            comboBoxPost.Location = new Point(156, 96);
            comboBoxPost.Name = "comboBoxPost";
            comboBoxPost.Size = new Size(151, 28);
            comboBoxPost.TabIndex = 5;
            // 
            // textBoxFirstName
            // 
            textBoxFirstName.Location = new Point(156, 13);
            textBoxFirstName.Name = "textBoxFirstName";
            textBoxFirstName.Size = new Size(125, 27);
            textBoxFirstName.TabIndex = 6;
            // 
            // textBoxLastName
            // 
            textBoxLastName.Location = new Point(156, 52);
            textBoxLastName.Name = "textBoxLastName";
            textBoxLastName.Size = new Size(125, 27);
            textBoxLastName.TabIndex = 7;
            // 
            // FormEmployee
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBoxLastName);
            Controls.Add(textBoxFirstName);
            Controls.Add(comboBoxPost);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(labelPost);
            Controls.Add(labelLastName);
            Controls.Add(labelFirstName);
            Name = "FormEmployee";
            Text = "Сотрудник";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelFirstName;
        private Label labelLastName;
        private Label labelPost;
        private Button buttonSave;
        private Button buttonCancel;
        private ComboBox comboBoxPost;
        private TextBox textBoxFirstName;
        private TextBox textBoxLastName;
    }
}