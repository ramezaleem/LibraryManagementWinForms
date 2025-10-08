using System.Data.SqlClient;

namespace CRUD_Library;
public partial class Update : Form
{
    SqlConnection cn = new SqlConnection("Data Source=RAMEZALEEM\\TRAINEE;Initial Catalog=SqlWindowsForms_Library;Integrated Security=True;TrustServerCertificate=True;");
    SqlCommand cmd;
    SqlDataReader dr;
    public Update ()
    {
        InitializeComponent();
    }

    private void Update_Load ( object sender, EventArgs e )
    {

    }

    private void showBtn_Click ( object sender, EventArgs e )
    {
        if (string.IsNullOrWhiteSpace(txtBookId.Text))
        {
            MessageBox.Show("برجاء إدخال رقم الكتاب.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            string query = "SELECT Id, Title, Author, Publish_Date, Pages_Number FROM Books WHERE Id = @Id";
            cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@Id", txtBookId.Text);

            cn.Open();
            dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtTitle.Text = dr["Title"].ToString();
                txtAuthor.Text = dr["Author"].ToString();
                txtDateOfP.Text = Convert.ToDateTime(dr["Publish_Date"]).ToString("yyyy-MM-dd");
                txtNumOfPages.Text = dr["Pages_Number"].ToString();
            }
            else
            {
                MessageBox.Show("الكتاب غير موجود بالمعرف المدخل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTitle.Text = "";
                txtAuthor.Text = "";
                txtDateOfP.Text = "";
                txtNumOfPages.Text = "";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (dr != null && !dr.IsClosed)
                dr.Close();
            if (cn.State == System.Data.ConnectionState.Open)
                cn.Close();
        }
    }

    private void cancelBtn_Click ( object sender, EventArgs e )
    {
        this.Close();
    }

    private void updateBtn_Click ( object sender, EventArgs e )
    {
        if (string.IsNullOrWhiteSpace(txtBookId.Text))
        {
            MessageBox.Show("برجاء إدخال رقم الكتاب لتحديثه.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            string query = "UPDATE Books SET Author = @Author, Title = @Title, Publish_Date = @Publish_Date, Pages_Number = @Pages_Number WHERE Id = @Id";
            cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@Author", txtAuthor.Text);
            cmd.Parameters.AddWithValue("@Title", txtTitle.Text);
            cmd.Parameters.AddWithValue("@Publish_Date", txtDateOfP.Value);
            cmd.Parameters.AddWithValue("@Pages_Number", txtNumOfPages.Text);
            cmd.Parameters.AddWithValue("@Id", txtBookId.Text);

            cn.Open();
            int rowsAffected = cmd.ExecuteNonQuery();

            if (rowsAffected > 0)
                MessageBox.Show("تم التحديث بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("لم يتم العثور على الكتاب بالمعرف المدخل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (cn.State == System.Data.ConnectionState.Open)
                cn.Close();
        }
    }

}
