namespace CRUD_Library;

partial class CRUDStoredProcedure
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose ( bool disposing )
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
    private void InitializeComponent ()
    {
        panel1 = new Panel();
        txtId = new TextBox();
        txtTitle = new TextBox();
        txtAuthor = new TextBox();
        txtNumberOfP = new TextBox();
        txtDateOfP = new DateTimePicker();
        label6 = new Label();
        label2 = new Label();
        label3 = new Label();
        label4 = new Label();
        label5 = new Label();
        label1 = new Label();
        panel2 = new Panel();
        dataGridView1 = new DataGridView();
        label7 = new Label();
        panel3 = new Panel();
        addBtn = new Button();
        closeBtn = new Button();
        updateBtn = new Button();
        deleteBtn = new Button();
        newBtn = new Button();
        label8 = new Label();
        panel1.SuspendLayout();
        panel2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        panel3.SuspendLayout();
        SuspendLayout();
        // 
        // panel1
        // 
        panel1.BorderStyle = BorderStyle.Fixed3D;
        panel1.Controls.Add(txtId);
        panel1.Controls.Add(txtTitle);
        panel1.Controls.Add(txtAuthor);
        panel1.Controls.Add(txtNumberOfP);
        panel1.Controls.Add(txtDateOfP);
        panel1.Controls.Add(label6);
        panel1.Controls.Add(label2);
        panel1.Controls.Add(label3);
        panel1.Controls.Add(label4);
        panel1.Controls.Add(label5);
        panel1.Location = new Point(16, 56);
        panel1.Name = "panel1";
        panel1.Size = new Size(436, 276);
        panel1.TabIndex = 0;
        panel1.Paint += panel1_Paint_1;
        // 
        // txtId
        // 
        txtId.Location = new Point(195, 28);
        txtId.Name = "txtId";
        txtId.Size = new Size(224, 23);
        txtId.TabIndex = 3;
        // 
        // txtTitle
        // 
        txtTitle.Location = new Point(195, 70);
        txtTitle.Name = "txtTitle";
        txtTitle.Size = new Size(224, 23);
        txtTitle.TabIndex = 4;
        // 
        // txtAuthor
        // 
        txtAuthor.Location = new Point(195, 114);
        txtAuthor.Name = "txtAuthor";
        txtAuthor.Size = new Size(224, 23);
        txtAuthor.TabIndex = 5;
        // 
        // txtNumberOfP
        // 
        txtNumberOfP.Location = new Point(195, 157);
        txtNumberOfP.Name = "txtNumberOfP";
        txtNumberOfP.Size = new Size(224, 23);
        txtNumberOfP.TabIndex = 2;
        // 
        // txtDateOfP
        // 
        txtDateOfP.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        txtDateOfP.Location = new Point(195, 200);
        txtDateOfP.Name = "txtDateOfP";
        txtDateOfP.Size = new Size(224, 23);
        txtDateOfP.TabIndex = 3;
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label6.Location = new Point(13, 201);
        label6.Name = "label6";
        label6.Size = new Size(162, 21);
        label6.TabIndex = 6;
        label6.Text = "Date Of Publishing :";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label2.Location = new Point(13, 158);
        label2.Name = "label2";
        label2.Size = new Size(152, 21);
        label2.TabIndex = 2;
        label2.Text = "Number Of Pages :";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label3.Location = new Point(13, 115);
        label3.Name = "label3";
        label3.Size = new Size(114, 21);
        label3.TabIndex = 3;
        label3.Text = "Book Author :";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label4.Location = new Point(13, 71);
        label4.Name = "label4";
        label4.Size = new Size(95, 21);
        label4.TabIndex = 4;
        label4.Text = "Book Title :";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label5.Location = new Point(13, 29);
        label5.Name = "label5";
        label5.Size = new Size(78, 21);
        label5.TabIndex = 5;
        label5.Text = "Book ID :";
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label1.Location = new Point(31, 46);
        label1.Name = "label1";
        label1.Size = new Size(64, 21);
        label1.TabIndex = 1;
        label1.Text = "Books :";
        // 
        // panel2
        // 
        panel2.BorderStyle = BorderStyle.Fixed3D;
        panel2.Controls.Add(dataGridView1);
        panel2.Location = new Point(475, 56);
        panel2.Name = "panel2";
        panel2.Size = new Size(461, 276);
        panel2.TabIndex = 2;
        // 
        // dataGridView1
        // 
        dataGridView1.AllowUserToAddRows = false;
        dataGridView1.AllowUserToDeleteRows = false;
        dataGridView1.AllowUserToResizeColumns = false;
        dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView1.Location = new Point(17, 12);
        dataGridView1.Name = "dataGridView1";
        dataGridView1.Size = new Size(419, 245);
        dataGridView1.TabIndex = 0;
        dataGridView1.Click += dataGridView1_Click;
        // 
        // label7
        // 
        label7.AutoSize = true;
        label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label7.Location = new Point(507, 46);
        label7.Name = "label7";
        label7.Size = new Size(94, 21);
        label7.TabIndex = 3;
        label7.Text = "Books List :";
        // 
        // panel3
        // 
        panel3.BorderStyle = BorderStyle.Fixed3D;
        panel3.Controls.Add(addBtn);
        panel3.Controls.Add(closeBtn);
        panel3.Controls.Add(updateBtn);
        panel3.Controls.Add(deleteBtn);
        panel3.Controls.Add(newBtn);
        panel3.Location = new Point(43, 383);
        panel3.Name = "panel3";
        panel3.Size = new Size(893, 78);
        panel3.TabIndex = 4;
        panel3.Paint += panel3_Paint;
        // 
        // addBtn
        // 
        addBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        addBtn.Location = new Point(223, 23);
        addBtn.Name = "addBtn";
        addBtn.Size = new Size(75, 28);
        addBtn.TabIndex = 10;
        addBtn.Text = "Add";
        addBtn.UseVisualStyleBackColor = true;
        addBtn.Click += addBtn_Click;
        // 
        // closeBtn
        // 
        closeBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        closeBtn.Location = new Point(775, 23);
        closeBtn.Name = "closeBtn";
        closeBtn.Size = new Size(75, 28);
        closeBtn.TabIndex = 9;
        closeBtn.Text = "Close";
        closeBtn.UseVisualStyleBackColor = true;
        // 
        // updateBtn
        // 
        updateBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        updateBtn.Location = new Point(591, 23);
        updateBtn.Name = "updateBtn";
        updateBtn.Size = new Size(75, 28);
        updateBtn.TabIndex = 8;
        updateBtn.Text = "Update";
        updateBtn.UseVisualStyleBackColor = true;
        updateBtn.Click += updateBtn_Click;
        // 
        // deleteBtn
        // 
        deleteBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        deleteBtn.Location = new Point(407, 23);
        deleteBtn.Name = "deleteBtn";
        deleteBtn.Size = new Size(75, 28);
        deleteBtn.TabIndex = 7;
        deleteBtn.Text = "Delete";
        deleteBtn.UseVisualStyleBackColor = true;
        deleteBtn.Click += deleteBtn_Click;
        // 
        // newBtn
        // 
        newBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        newBtn.Location = new Point(39, 23);
        newBtn.Name = "newBtn";
        newBtn.Size = new Size(75, 28);
        newBtn.TabIndex = 6;
        newBtn.Text = "New";
        newBtn.UseVisualStyleBackColor = true;
        // 
        // label8
        // 
        label8.AutoSize = true;
        label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label8.Location = new Point(58, 374);
        label8.Name = "label8";
        label8.Size = new Size(102, 21);
        label8.TabIndex = 5;
        label8.Text = "Operations :";
        label8.Click += label8_Click;
        // 
        // CRUDStoredProcedure
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.ActiveCaption;
        ClientSize = new Size(948, 499);
        Controls.Add(label8);
        Controls.Add(panel3);
        Controls.Add(label7);
        Controls.Add(panel2);
        Controls.Add(label1);
        Controls.Add(panel1);
        Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        MaximizeBox = false;
        Name = "CRUDStoredProcedure";
        Text = "CRUDStoredProcedure";
        Load += CRUDStoredProcedure_Load;
        panel1.ResumeLayout(false);
        panel1.PerformLayout();
        panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        panel3.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel panel1;
    private Label label6;
    private Label label2;
    private Label label3;
    private Label label4;
    private Label label5;
    private Label label1;
    private TextBox txtId;
    private TextBox txtTitle;
    private TextBox txtAuthor;
    private TextBox txtNumberOfP;
    private DateTimePicker txtDateOfP;
    private Panel panel2;
    private DataGridView dataGridView1;
    private Label label7;
    private Panel panel3;
    private Label label8;
    private Button adddBtn;
    private Button closeBtn;
    private Button updateBtn;
    private Button deleteBtn;
    private Button newBtn;
    private Button addBtn;
}