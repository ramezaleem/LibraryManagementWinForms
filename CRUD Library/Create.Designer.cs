namespace CRUD_Library
{
    partial class Create
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent ()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtId = new TextBox();
            txtNumberOfP = new TextBox();
            txtAuthor = new TextBox();
            txtTitle = new TextBox();
            txtDateOfPublishing = new DateTimePicker();
            addBtn = new Button();
            cancelBtn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(32, 33);
            label1.Name = "label1";
            label1.Size = new Size(123, 21);
            label1.TabIndex = 0;
            label1.Text = "Add New Book";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(61, 92);
            label2.Name = "label2";
            label2.Size = new Size(82, 21);
            label2.TabIndex = 1;
            label2.Text = " Book ID :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(61, 251);
            label3.Name = "label3";
            label3.Size = new Size(162, 21);
            label3.TabIndex = 2;
            label3.Text = "Date Of Publishing :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(61, 211);
            label4.Name = "label4";
            label4.Size = new Size(152, 21);
            label4.TabIndex = 3;
            label4.Text = "Number Of Pages :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(61, 173);
            label5.Name = "label5";
            label5.Size = new Size(118, 21);
            label5.TabIndex = 4;
            label5.Text = " Book Author :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(61, 133);
            label6.Name = "label6";
            label6.Size = new Size(99, 21);
            label6.TabIndex = 5;
            label6.Text = " Book Title :";
            // 
            // txtId
            // 
            txtId.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtId.Location = new Point(238, 92);
            txtId.Name = "txtId";
            txtId.Size = new Size(285, 29);
            txtId.TabIndex = 6;
            // 
            // txtNumberOfP
            // 
            txtNumberOfP.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNumberOfP.Location = new Point(238, 211);
            txtNumberOfP.Name = "txtNumberOfP";
            txtNumberOfP.Size = new Size(285, 29);
            txtNumberOfP.TabIndex = 7;
            // 
            // txtAuthor
            // 
            txtAuthor.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAuthor.Location = new Point(238, 173);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(285, 29);
            txtAuthor.TabIndex = 8;
            // 
            // txtTitle
            // 
            txtTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTitle.Location = new Point(238, 133);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(285, 29);
            txtTitle.TabIndex = 9;
            // 
            // txtDateOfPublishing
            // 
            txtDateOfPublishing.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtDateOfPublishing.Location = new Point(239, 251);
            txtDateOfPublishing.Name = "txtDateOfPublishing";
            txtDateOfPublishing.Size = new Size(284, 29);
            txtDateOfPublishing.TabIndex = 10;
            // 
            // addBtn
            // 
            addBtn.BackColor = Color.FromArgb(0, 192, 0);
            addBtn.FlatStyle = FlatStyle.Popup;
            addBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addBtn.ForeColor = Color.White;
            addBtn.Location = new Point(448, 353);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(75, 35);
            addBtn.TabIndex = 11;
            addBtn.Text = "Add";
            addBtn.UseVisualStyleBackColor = false;
            addBtn.Click += addBtn_Click;
            // 
            // cancelBtn
            // 
            cancelBtn.BackColor = Color.FromArgb(192, 0, 0);
            cancelBtn.FlatStyle = FlatStyle.Popup;
            cancelBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cancelBtn.ForeColor = Color.White;
            cancelBtn.Location = new Point(367, 353);
            cancelBtn.Name = "cancelBtn";
            cancelBtn.Size = new Size(75, 35);
            cancelBtn.TabIndex = 12;
            cancelBtn.Text = "Cancel";
            cancelBtn.UseVisualStyleBackColor = false;
            cancelBtn.Click += cancelBtn_Click;
            // 
            // Create
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            ClientSize = new Size(555, 450);
            Controls.Add(cancelBtn);
            Controls.Add(addBtn);
            Controls.Add(txtDateOfPublishing);
            Controls.Add(txtTitle);
            Controls.Add(txtAuthor);
            Controls.Add(txtNumberOfP);
            Controls.Add(txtId);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "Create";
            Text = "Create";
            Load += Create_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtId;
        private TextBox txtNumberOfP;
        private TextBox txtAuthor;
        private TextBox txtTitle;
        private DateTimePicker txtDateOfPublishing;
        private Button addBtn;
        private Button cancelBtn;
    }
}
