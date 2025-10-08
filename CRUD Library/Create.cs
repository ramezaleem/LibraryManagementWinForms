using System.Data.SqlClient;

namespace CRUD_Library
{
    public partial class Create : Form
    {
        SqlConnection cn = new SqlConnection("Data Source=RAMEZALEEM\\TRAINEE;Initial Catalog=SqlWindowsForms_Library;Integrated Security=True;TrustServerCertificate=True;");
        public Create ()
        {
            InitializeComponent();
        }

        private void Create_Load ( object sender, EventArgs e )
        {

        }

        private void addBtn_Click ( object sender, EventArgs e )
        {
            try
            {
                SqlCommand cmd;
                cmd = new SqlCommand("insert into books(Id, Title,Author,Publish_Date,Pages_Number) values ('" + txtId.Text + "', '" + txtTitle.Text + "','" + txtAuthor.Text + "', '" + txtDateOfPublishing.Value + "', '" + txtNumberOfP.Text + "')", cn);
                cn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Book Added Successful !", "Add", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void cancelBtn_Click ( object sender, EventArgs e )
        {
            this.Close();
        }


    }
}
