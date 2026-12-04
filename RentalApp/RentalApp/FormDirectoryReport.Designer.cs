namespace RentalApp
{
    partial class FormDirectoryReport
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
            checkBoxClients = new CheckBox();
            checkBoxEmployees = new CheckBox();
            checkBoxMediaProducts = new CheckBox();
            buttonBuild = new Button();
            SuspendLayout();
            // 
            // checkBoxClients
            // 
            checkBoxClients.AutoSize = true;
            checkBoxClients.Location = new Point(51, 39);
            checkBoxClients.Name = "checkBoxClients";
            checkBoxClients.Size = new Size(91, 24);
            checkBoxClients.TabIndex = 0;
            checkBoxClients.Text = "Клиенты";
            checkBoxClients.UseVisualStyleBackColor = true;
            // 
            // checkBoxEmployees
            // 
            checkBoxEmployees.AutoSize = true;
            checkBoxEmployees.Location = new Point(51, 69);
            checkBoxEmployees.Name = "checkBoxEmployees";
            checkBoxEmployees.Size = new Size(113, 24);
            checkBoxEmployees.TabIndex = 1;
            checkBoxEmployees.Text = "Сотрудники";
            checkBoxEmployees.UseVisualStyleBackColor = true;
            // 
            // checkBoxMediaProducts
            // 
            checkBoxMediaProducts.AutoSize = true;
            checkBoxMediaProducts.Location = new Point(51, 99);
            checkBoxMediaProducts.Name = "checkBoxMediaProducts";
            checkBoxMediaProducts.Size = new Size(73, 24);
            checkBoxMediaProducts.TabIndex = 2;
            checkBoxMediaProducts.Text = "Диски";
            checkBoxMediaProducts.UseVisualStyleBackColor = true;
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(51, 142);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(176, 29);
            buttonBuild.TabIndex = 3;
            buttonBuild.Text = "Сформировать Word";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += buttonBuild_Click;
            // 
            // FormDirectoryReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonBuild);
            Controls.Add(checkBoxMediaProducts);
            Controls.Add(checkBoxEmployees);
            Controls.Add(checkBoxClients);
            Name = "FormDirectoryReport";
            Text = "FormDirectoryReport";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxClients;
        private CheckBox checkBoxEmployees;
        private CheckBox checkBoxMediaProducts;
        private Button buttonBuild;
    }
}