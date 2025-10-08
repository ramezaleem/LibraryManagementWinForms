namespace CRUD_Library;

partial class Update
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
        label6 = new Label();
        txtNumOfPages = new TextBox();
        txtAuthor = new TextBox();
        txtTitle = new TextBox();
        txtDateOfP = new DateTimePicker();
        updateBtn = new Button();
        cancelBtn = new Button();
        txtBookId = new TextBox();
        showBtn = new Button();
        SuspendLayout();
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label1.Location = new Point(25, 43);
        label1.Name = "label1";
        label1.Size = new Size(180, 21);
        label1.TabIndex = 0;
        label1.Text = "Enter The ID Of Book : ";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label2.Location = new Point(52, 90);
        label2.Name = "label2";
        label2.Size = new Size(120, 21);
        label2.TabIndex = 1;
        label2.Text = "Book Details :-";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label3.Location = new Point(107, 267);
        label3.Name = "label3";
        label3.Size = new Size(162, 21);
        label3.TabIndex = 2;
        label3.Text = "Date Of Publishing :";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label4.Location = new Point(107, 227);
        label4.Name = "label4";
        label4.Size = new Size(152, 21);
        label4.TabIndex = 3;
        label4.Text = "Number Of Pages :";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label5.Location = new Point(107, 187);
        label5.Name = "label5";
        label5.Size = new Size(114, 21);
        label5.TabIndex = 4;
        label5.Text = "Book Author :";
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label6.Location = new Point(110, 147);
        label6.Name = "label6";
        label6.Size = new Size(95, 21);
        label6.TabIndex = 5;
        label6.Text = "Book Title :";
        // 
        // txtNumOfPages
        // 
        txtNumOfPages.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        txtNumOfPages.Location = new Point(292, 223);
        txtNumOfPages.Name = "txtNumOfPages";
        txtNumOfPages.Size = new Size(310, 29);
        txtNumOfPages.TabIndex = 6;
        // 
        // txtAuthor
        // 
        txtAuthor.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        txtAuthor.Location = new Point(292, 183);
        txtAuthor.Name = "txtAuthor";
        txtAuthor.Size = new Size(310, 29);
        txtAuthor.TabIndex = 7;
        // 
        // txtTitle
        // 
        txtTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        txtTitle.Location = new Point(292, 143);
        txtTitle.Name = "txtTitle";
        txtTitle.Size = new Size(310, 29);
        txtTitle.TabIndex = 8;
        // 
        // txtDateOfP
        // 
        txtDateOfP.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        txtDateOfP.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        txtDateOfP.Location = new Point(292, 263);
        txtDateOfP.Name = "txtDateOfP";
        txtDateOfP.Size = new Size(310, 29);
        txtDateOfP.TabIndex = 9;
        // 
        // updateBtn
        // 
        updateBtn.BackColor = Color.FromArgb(255, 128, 0);
        updateBtn.FlatStyle = FlatStyle.Popup;
        updateBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        updateBtn.ForeColor = Color.White;
        updateBtn.Location = new Point(534, 381);
        updateBtn.Name = "updateBtn";
        updateBtn.Size = new Size(75, 33);
        updateBtn.TabIndex = 10;
        updateBtn.Text = "Update";
        updateBtn.UseVisualStyleBackColor = false;
        updateBtn.Click += updateBtn_Click;
        // 
        // cancelBtn
        // 
        cancelBtn.BackColor = Color.FromArgb(192, 0, 0);
        cancelBtn.FlatStyle = FlatStyle.Popup;
        cancelBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        cancelBtn.ForeColor = Color.White;
        cancelBtn.Location = new Point(453, 381);
        cancelBtn.Name = "cancelBtn";
        cancelBtn.Size = new Size(75, 33);
        cancelBtn.TabIndex = 11;
        cancelBtn.Text = "Cancel";
        cancelBtn.UseVisualStyleBackColor = false;
        cancelBtn.Click += cancelBtn_Click;
        // 
        // txtBookId
        // 
        txtBookId.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        txtBookId.Location = new Point(233, 39);
        txtBookId.Name = "txtBookId";
        txtBookId.Size = new Size(267, 29);
        txtBookId.TabIndex = 12;
        // 
        // showBtn
        // 
        showBtn.BackColor = Color.PaleGreen;
        showBtn.FlatStyle = FlatStyle.Popup;
        showBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        showBtn.ForeColor = Color.Black;
        showBtn.Location = new Point(527, 37);
        showBtn.Name = "showBtn";
        showBtn.Size = new Size(75, 33);
        showBtn.TabIndex = 13;
        showBtn.Text = "Show";
        showBtn.UseVisualStyleBackColor = false;
        showBtn.Click += showBtn_Click;
        // 
        // Update
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.AppWorkspace;
        ClientSize = new Size(632, 450);
        Controls.Add(showBtn);
        Controls.Add(txtBookId);
        Controls.Add(cancelBtn);
        Controls.Add(updateBtn);
        Controls.Add(txtDateOfP);
        Controls.Add(txtTitle);
        Controls.Add(txtAuthor);
        Controls.Add(txtNumOfPages);
        Controls.Add(label6);
        Controls.Add(label5);
        Controls.Add(label4);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        FormBorderStyle = FormBorderStyle.Fixed3D;
        MaximizeBox = false;
        Name = "Update";
        Text = "Update";
        Load += Update_Load;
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
    private TextBox txtNumOfPages;
    private TextBox txtAuthor;
    private TextBox txtTitle;
    private DateTimePicker txtDateOfP;
    private Button updateBtn;
    private Button cancelBtn;
    private TextBox txtBookId;
    private Button showBtn;
}