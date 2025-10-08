using System.Data;
using System.Data.SqlClient;

namespace CRUD_Library;
public partial class Read : Form
{
    SqlConnection cn = new SqlConnection("Data Source=RAMEZALEEM\\TRAINEE;Initial Catalog=SqlWindowsForms_Library;Integrated Security=True;TrustServerCertificate=True;");
    SqlDataAdapter _dataAdapter;
    DataTable _dataTable = new DataTable();
    public Read ()
    {
        InitializeComponent();

        _dataAdapter = new SqlDataAdapter("SELECT * FROM Books", cn);

        _dataAdapter.Fill(_dataTable);
        dataGridView1.DataSource = _dataTable;
    }

    private void Read_Load ( object sender, EventArgs e )
    {
        for (int i = 0 ; i < dataGridView1.Rows.Count ; i++)
        {
            if (i % 2 == 0)
            {
                // صف الزوجي (0, 2, 4...) - لون فاتح
                dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.LightBlue;
            }
            else
            {
                // صف الفردي (1, 3, 5...) - لون غامق أو مختلف
                dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.LightGray;
            }
        }
    }
}

