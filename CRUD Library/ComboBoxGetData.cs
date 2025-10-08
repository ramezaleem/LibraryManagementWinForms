using System.Data;
using System.Data.SqlClient;

namespace CRUD_Library;
public partial class ComboBoxGetData : Form
{

    SqlConnection cn = new SqlConnection("Data Source=RAMEZALEEM\\TRAINEE;Initial Catalog=SqlWindowsForms_Library;Integrated Security=True;TrustServerCertificate=True;");
    SqlCommand _command;
    SqlDataAdapter _dataAdapter;
    DataTable _dataTableComboBox = new DataTable();
    DataTable _dataTabletxtBox = new DataTable();
    public ComboBoxGetData ()
    {
        InitializeComponent();

        _dataAdapter = new SqlDataAdapter("select * from Books;", cn);
        _dataAdapter.Fill(_dataTableComboBox);
        comboBox1.DataSource = _dataTableComboBox;

        comboBox1.DisplayMember = "Title";
        comboBox1.ValueMember = "Id";
    }

    private void ComboBoxGetData_Load ( object sender, EventArgs e )
    {

    }

    private void comboBox1_SelectedIndexChanged ( object sender, EventArgs e )
    {
        try
        {
            _dataTabletxtBox.Clear();
            _dataAdapter = new SqlDataAdapter("select * from Books Where Id = '" + comboBox1.SelectedValue + "' ", cn);
            _dataAdapter.Fill(_dataTabletxtBox);
            DataRowCollection dataRowCollection = _dataTabletxtBox.Rows;

            txtTitle.Text = dataRowCollection[0]["Title"].ToString();
            txtAuthor.Text = dataRowCollection[0]["Author"].ToString();
            txtNumberOfP.Text = dataRowCollection[0]["Pages_Number"].ToString();
            dateOfPublishing.Text = dataRowCollection[0]["Publish_Date"].ToString();
        }
        catch
        {
            return;
        }
    }
}
