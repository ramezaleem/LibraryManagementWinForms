namespace CRUD_Library;

partial class BackUpDbButton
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
        backupDbBtn = new Button();
        button1 = new Button();
        SuspendLayout();
        // 
        // backupDbBtn
        // 
        backupDbBtn.Location = new Point(145, 117);
        backupDbBtn.Name = "backupDbBtn";
        backupDbBtn.Size = new Size(112, 39);
        backupDbBtn.TabIndex = 0;
        backupDbBtn.Text = "BackUp Database";
        backupDbBtn.UseVisualStyleBackColor = true;
        backupDbBtn.Click += backupDbBtn_Click;
        // 
        // button1
        // 
        button1.Location = new Point(364, 117);
        button1.Name = "button1";
        button1.Size = new Size(112, 39);
        button1.TabIndex = 1;
        button1.Text = "Restore Database";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // BackUpDbButton
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.AppWorkspace;
        ClientSize = new Size(691, 450);
        Controls.Add(button1);
        Controls.Add(backupDbBtn);
        Name = "BackUpDbButton";
        Text = "BackUpDBButton";
        ResumeLayout(false);
    }

    #endregion

    private Button backupDbBtn;
    private Button button1;
}