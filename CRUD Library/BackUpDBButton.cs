using System.Data;
using System.Data.SqlClient;

namespace CRUD_Library;
public partial class BackUpDbButton : Form
{
    SqlConnection cn = new SqlConnection("Data Source=RAMEZALEEM\\TRAINEE;Initial Catalog=SqlWindowsForms_Library;Integrated Security=True;TrustServerCertificate=True;");
    SqlCommand _command;
    SqlDataAdapter _dataAdapter;
    DataTable _dataTable = new DataTable();
    public BackUpDbButton ()
    {
        InitializeComponent();
    }

    private void backupDbBtn_Click ( object sender, EventArgs e )
    {

        try
        {
            string backupPath = @"E:\BackUp - TRANIEE\MyDatabaseBackup.bak"; // مسار حفظ النسخة الاحتياطية
            string backupQuery = $"BACKUP DATABASE [SqlWindowsForms_Library] TO DISK = '{backupPath}' WITH FORMAT, INIT, SKIP, NOREWIND, NOUNLOAD, STATS = 10";

            using (SqlConnection cn = new SqlConnection("Data Source=RAMEZALEEM\\TRAINEE;Initial Catalog=SqlWindowsForms_Library;Integrated Security=True;TrustServerCertificate=True;"))
            {
                using (SqlCommand cmd = new SqlCommand(backupQuery, cn))
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("تم عمل النسخة الاحتياطية بنجاح");
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناء عمل النسخة الاحتياطية: " + ex.Message);
        }
    }

    private void button1_Click ( object sender, EventArgs e )
    {
        try
        {
            string backupPath = @"E:\BackUp - TRANIEE\MyDatabaseBackup.bak"; // مسار ملف النسخة الاحتياطية
            string restoreQuery = $@"
            USE master;
            ALTER DATABASE [SqlWindowsForms_Library] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
            RESTORE DATABASE [SqlWindowsForms_Library] FROM DISK = '{backupPath}' WITH REPLACE;
            ALTER DATABASE [SqlWindowsForms_Library] SET MULTI_USER;";

            using (SqlConnection cn = new SqlConnection("Data Source=RAMEZALEEM\\TRAINEE;Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True;"))
            {
                using (SqlCommand cmd = new SqlCommand(restoreQuery, cn))
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("تم استرجاع قاعدة البيانات بنجاح");
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناء استرجاع قاعدة البيانات: " + ex.Message);
        }
    }
}

