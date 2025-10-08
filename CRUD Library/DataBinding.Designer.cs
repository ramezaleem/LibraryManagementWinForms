namespace CRUD_Library;

partial class DataBinding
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
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        label4 = new Label();
        label5 = new Label();
        txtId = new TextBox();
        txtNumOfPages = new TextBox();
        txtAuthor = new TextBox();
        txtTitle = new TextBox();
        txtDateOfP = new DateTimePicker();
        button1 = new Button();
        button2 = new Button();
        button3 = new Button();
        button4 = new Button();
        labelText = new Label();
        addBtn = new Button();
        newBtn = new Button();
        editBtn = new Button();
        deleteBtn = new Button();
        SuspendLayout();
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label1.Location = new Point(59, 66);
        label1.Name = "label1";
        label1.Size = new Size(78, 21);
        label1.TabIndex = 0;
        label1.Text = "Book ID :";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label2.Location = new Point(59, 214);
        label2.Name = "label2";
        label2.Size = new Size(162, 21);
        label2.TabIndex = 1;
        label2.Text = "Date Of Publishing :";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label3.Location = new Point(59, 177);
        label3.Name = "label3";
        label3.Size = new Size(152, 21);
        label3.TabIndex = 2;
        label3.Text = "Number Of Pages :";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label4.Location = new Point(59, 140);
        label4.Name = "label4";
        label4.Size = new Size(114, 21);
        label4.TabIndex = 3;
        label4.Text = "Book Author :";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label5.Location = new Point(59, 103);
        label5.Name = "label5";
        label5.Size = new Size(95, 21);
        label5.TabIndex = 4;
        label5.Text = "Book Title :";
        // 
        // txtId
        // 
        txtId.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        txtId.Location = new Point(232, 64);
        txtId.Name = "txtId";
        txtId.Size = new Size(229, 29);
        txtId.TabIndex = 5;
        // 
        // txtNumOfPages
        // 
        txtNumOfPages.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        txtNumOfPages.Location = new Point(232, 175);
        txtNumOfPages.Name = "txtNumOfPages";
        txtNumOfPages.Size = new Size(229, 29);
        txtNumOfPages.TabIndex = 7;
        // 
        // txtAuthor
        // 
        txtAuthor.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        txtAuthor.Location = new Point(232, 138);
        txtAuthor.Name = "txtAuthor";
        txtAuthor.Size = new Size(229, 29);
        txtAuthor.TabIndex = 8;
        // 
        // txtTitle
        // 
        txtTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        txtTitle.Location = new Point(232, 101);
        txtTitle.Name = "txtTitle";
        txtTitle.Size = new Size(229, 29);
        txtTitle.TabIndex = 9;
        // 
        // txtDateOfP
        // 
        txtDateOfP.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        txtDateOfP.Location = new Point(232, 212);
        txtDateOfP.Name = "txtDateOfP";
        txtDateOfP.Size = new Size(229, 29);
        txtDateOfP.TabIndex = 10;
        // 
        // button1
        // 
        button1.BackColor = Color.Black;
        button1.FlatStyle = FlatStyle.Popup;
        button1.ForeColor = Color.White;
        button1.Location = new Point(319, 352);
        button1.Name = "button1";
        button1.Size = new Size(81, 39);
        button1.TabIndex = 11;
        button1.Text = ">>";
        button1.UseVisualStyleBackColor = false;
        button1.Click += button1_Click;
        // 
        // button2
        // 
        button2.BackColor = Color.Black;
        button2.FlatStyle = FlatStyle.Popup;
        button2.ForeColor = Color.White;
        button2.Location = new Point(415, 352);
        button2.Name = "button2";
        button2.Size = new Size(81, 39);
        button2.TabIndex = 12;
        button2.Text = ">> ||";
        button2.UseVisualStyleBackColor = false;
        button2.Click += button2_Click;
        // 
        // button3
        // 
        button3.BackColor = Color.Black;
        button3.FlatStyle = FlatStyle.Popup;
        button3.ForeColor = Color.White;
        button3.Location = new Point(112, 352);
        button3.Name = "button3";
        button3.Size = new Size(81, 39);
        button3.TabIndex = 14;
        button3.Text = "<<";
        button3.UseVisualStyleBackColor = false;
        button3.Click += button3_Click;
        // 
        // button4
        // 
        button4.BackColor = Color.Black;
        button4.FlatStyle = FlatStyle.Popup;
        button4.ForeColor = Color.White;
        button4.Location = new Point(16, 352);
        button4.Name = "button4";
        button4.Size = new Size(81, 39);
        button4.TabIndex = 13;
        button4.Text = "|| <<";
        button4.UseVisualStyleBackColor = false;
        button4.Click += button4_Click;
        // 
        // labelText
        // 
        labelText.AutoSize = true;
        labelText.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
        labelText.Location = new Point(208, 352);
        labelText.Name = "labelText";
        labelText.Size = new Size(106, 37);
        labelText.TabIndex = 15;
        labelText.Text = "Details";
        // 
        // addBtn
        // 
        addBtn.BackColor = Color.Yellow;
        addBtn.FlatStyle = FlatStyle.Popup;
        addBtn.ForeColor = Color.Black;
        addBtn.Location = new Point(175, 288);
        addBtn.Name = "addBtn";
        addBtn.Size = new Size(75, 23);
        addBtn.TabIndex = 16;
        addBtn.Text = "Add";
        addBtn.UseVisualStyleBackColor = false;
        addBtn.Click += addBtn_Click;
        // 
        // newBtn
        // 
        newBtn.BackColor = Color.Lime;
        newBtn.FlatStyle = FlatStyle.Popup;
        newBtn.ForeColor = Color.Black;
        newBtn.Location = new Point(79, 288);
        newBtn.Name = "newBtn";
        newBtn.Size = new Size(75, 23);
        newBtn.TabIndex = 17;
        newBtn.Text = "New";
        newBtn.UseVisualStyleBackColor = false;
        newBtn.Click += newBtn_Click;
        // 
        // editBtn
        // 
        editBtn.BackColor = Color.FromArgb(255, 224, 192);
        editBtn.FlatStyle = FlatStyle.Popup;
        editBtn.ForeColor = Color.Black;
        editBtn.Location = new Point(367, 288);
        editBtn.Name = "editBtn";
        editBtn.Size = new Size(75, 23);
        editBtn.TabIndex = 18;
        editBtn.Text = "Edit";
        editBtn.UseVisualStyleBackColor = false;
        editBtn.Click += editBtn_Click;
        // 
        // deleteBtn
        // 
        deleteBtn.BackColor = Color.FromArgb(192, 0, 0);
        deleteBtn.FlatStyle = FlatStyle.Popup;
        deleteBtn.ForeColor = Color.White;
        deleteBtn.Location = new Point(271, 288);
        deleteBtn.Name = "deleteBtn";
        deleteBtn.Size = new Size(75, 23);
        deleteBtn.TabIndex = 19;
        deleteBtn.Text = "Delete";
        deleteBtn.UseVisualStyleBackColor = false;
        deleteBtn.Click += deleteBtn_Click;
        // 
        // DataBinding
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.AppWorkspace;
        ClientSize = new Size(518, 450);
        Controls.Add(deleteBtn);
        Controls.Add(editBtn);
        Controls.Add(newBtn);
        Controls.Add(addBtn);
        Controls.Add(labelText);
        Controls.Add(button3);
        Controls.Add(button4);
        Controls.Add(button2);
        Controls.Add(button1);
        Controls.Add(txtDateOfP);
        Controls.Add(txtTitle);
        Controls.Add(txtAuthor);
        Controls.Add(txtNumOfPages);
        Controls.Add(txtId);
        Controls.Add(label5);
        Controls.Add(label4);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        FormBorderStyle = FormBorderStyle.Fixed3D;
        Name = "DataBinding";
        Text = "DataBinding";
        Load += DataBinding_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label label1;
    private Label label2;
    private Label label3;
    private Label label4;
    private Label label5;
    private TextBox txtId;
    private TextBox txtNumOfPages;
    private TextBox txtAuthor;
    private TextBox txtTitle;
    private DateTimePicker txtDateOfP;
    private Button button1;
    private Button button2;
    private Button button3;
    private Button button4;
    private Label labelText;
    private Button addBtn;
    private Button newBtn;
    private Button editBtn;
    private Button deleteBtn;
}