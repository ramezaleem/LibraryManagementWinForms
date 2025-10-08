using System.Data.SqlClient;

namespace CRUD_Library;
public partial class Delete : Form
{
    SqlConnection cn = new SqlConnection("Data Source=RAMEZALEEM\\TRAINEE;Initial Catalog=SqlWindowsForms_Library;Integrated Security=True;TrustServerCertificate=True;");
    SqlCommand cmd;

    public Delete ()
    {
        InitializeComponent();
    }

    private void Delete_Load ( object sender, EventArgs e )
    {


    }

    private void textBox1_TextChanged ( object sender, EventArgs e )
    {

    }

    private void deleteBtn_Click ( object sender, EventArgs e )
    {
        try
        {
            cmd = new SqlCommand("Delete From Books where Id = ' " + textBox1.Text + " ' ", cn);
            cn.Open();
            cmd.ExecuteNonQuery();
            MessageBox.Show($"You Deleted Book With Id : {textBox1.Text} Successfully !", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (SqlException ex)
        {
            MessageBox.Show("Something Errors Occurs !" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            cn.Close();
        }

    }
}
