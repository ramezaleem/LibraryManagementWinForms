namespace CRUD_Library;

partial class ComboBoxGetData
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
        comboBox1 = new ComboBox();
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        label4 = new Label();
        label5 = new Label();
        dateOfPublishing = new DateTimePicker();
        txtNumberOfP = new TextBox();
        txtTitle = new TextBox();
        txtAuthor = new TextBox();
        SuspendLayout();
        // 
        // comboBox1
        // 
        comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBox1.FormattingEnabled = true;
        comboBox1.Location = new Point(214, 40);
        comboBox1.Name = "comboBox1";
        comboBox1.Size = new Size(219, 23);
        comboBox1.TabIndex = 0;
        comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label1.Location = new Point(62, 42);
        label1.Name = "label1";
        label1.Size = new Size(135, 21);
        label1.TabIndex = 1;
        label1.Text = "Select Books ID :";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label2.Location = new Point(39, 259);
        label2.Name = "label2";
        label2.Size = new Size(162, 21);
        label2.TabIndex = 2;
        label2.Text = "Date Of Publishing :";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label3.Location = new Point(39, 213);
        label3.Name = "label3";
        label3.Size = new Size(152, 21);
        label3.TabIndex = 3;
        label3.Text = "Number Of Pages :";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label4.Location = new Point(40, 167);
        label4.Name = "label4";
        label4.Size = new Size(114, 21);
        label4.TabIndex = 4;
        label4.Text = "Book Author :";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label5.Location = new Point(40, 121);
        label5.Name = "label5";
        label5.Size = new Size(95, 21);
        label5.TabIndex = 5;
        label5.Text = "Book Title :";
        // 
        // dateOfPublishing
        // 
        dateOfPublishing.Enabled = false;
        dateOfPublishing.Location = new Point(214, 258);
        dateOfPublishing.Name = "dateOfPublishing";
        dateOfPublishing.Size = new Size(236, 23);
        dateOfPublishing.TabIndex = 6;
        // 
        // txtNumberOfP
        // 
        txtNumberOfP.Location = new Point(214, 212);
        txtNumberOfP.Name = "txtNumberOfP";
        txtNumberOfP.ReadOnly = true;
        txtNumberOfP.Size = new Size(236, 23);
        txtNumberOfP.TabIndex = 7;
        // 
        // txtTitle
        // 
        txtTitle.Location = new Point(214, 120);
        txtTitle.Name = "txtTitle";
        txtTitle.ReadOnly = true;
        txtTitle.Size = new Size(236, 23);
        txtTitle.TabIndex = 8;
        // 
        // txtAuthor
        // 
        txtAuthor.Location = new Point(214, 166);
        txtAuthor.Name = "txtAuthor";
        txtAuthor.ReadOnly = true;
        txtAuthor.Size = new Size(236, 23);
        txtAuthor.TabIndex = 9;
        // 
        // ComboBoxGetData
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.AppWorkspace;
        ClientSize = new Size(494, 450);
        Controls.Add(txtAuthor);
        Controls.Add(txtTitle);
        Controls.Add(txtNumberOfP);
        Controls.Add(dateOfPublishing);
        Controls.Add(label5);
        Controls.Add(label4);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(comboBox1);
        Name = "ComboBoxGetData";
        Text = "ComboBoxGetData";
        Load += ComboBoxGetData_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private ComboBox comboBox1;
    private Label label1;
    private Label label2;
    private Label label3;
    private Label label4;
    private Label label5;
    private DateTimePicker dateOfPublishing;
    private TextBox txtNumberOfP;
    private TextBox txtTitle;
    private TextBox txtAuthor;
}