using System.Data;
using System.Data.SqlClient;

namespace CRUD_Library;
public partial class DataBinding : Form
{
    SqlConnection cn = new SqlConnection("Data Source=RAMEZALEEM\\TRAINEE;Initial Catalog=SqlWindowsForms_Library;Integrated Security=True;TrustServerCertificate=True;");
    SqlDataAdapter _dataAdapter;
    DataTable _dataTable = new DataTable();
    CurrencyManager cm;
    SqlCommandBuilder _sqlCommandBuilder;
    public DataBinding ()
    {
        InitializeComponent();

        _dataAdapter = new SqlDataAdapter("select * from Books", cn);
        _dataAdapter.Fill(_dataTable);

        txtId.DataBindings.Add("Text", _dataTable, "Id");
        txtAuthor.DataBindings.Add("Text", _dataTable, "Author");
        txtTitle.DataBindings.Add("Text", _dataTable, "Title");
        txtNumOfPages.DataBindings.Add("Text", _dataTable, "Pages_Number");
        txtDateOfP.DataBindings.Add("Text", _dataTable, "Publish_Date");

        cm = (CurrencyManager)this.BindingContext[_dataTable];
    }

    private void button1_Click ( object sender, EventArgs e )
    {
        cm.Position += 1;
        labelText.Text = (cm.Position + 1) + " / " + (_dataTable.Rows.Count);
    }

    private void button4_Click ( object sender, EventArgs e )
    {
        cm.Position = 0;
        labelText.Text = (cm.Position + 1) + " / " + (_dataTable.Rows.Count);
    }

    private void button3_Click ( object sender, EventArgs e )
    {
        cm.Position -= 1;
        labelText.Text = (cm.Position + 1) + " / " + (_dataTable.Rows.Count);
    }

    private void button2_Click ( object sender, EventArgs e )
    {
        cm.Position = _dataTable.Rows.Count - 1;
        labelText.Text = (cm.Position + 1) + " / " + (_dataTable.Rows.Count);
    }

    private void newBtn_Click ( object sender, EventArgs e )
    {
        cm.AddNew();
        txtId.Focus();
    }

    private void addBtn_Click ( object sender, EventArgs e )
    {
        cm.EndCurrentEdit();
        _sqlCommandBuilder = new SqlCommandBuilder(_dataAdapter);

        _dataAdapter.Update(_dataTable);
        MessageBox.Show("Added Successfully !", "Add", MessageBoxButtons.OK, MessageBoxIcon.Information);
        labelText.Text = (cm.Position + 1) + " / " + (_dataTable.Rows.Count);

    }

    private void deleteBtn_Click ( object sender, EventArgs e )
    {
        cm.RemoveAt(cm.Position);
        cm.EndCurrentEdit();
        _sqlCommandBuilder = new SqlCommandBuilder(_dataAdapter);

        _dataAdapter.Update(_dataTable);
        MessageBox.Show("Deleted Successfully !", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        labelText.Text = (cm.Position + 1) + " / " + (_dataTable.Rows.Count);

    }

    private void DataBinding_Load ( object sender, EventArgs e )
    {

    }

    private void editBtn_Click ( object sender, EventArgs e )
    {
        cm.EndCurrentEdit();
        _sqlCommandBuilder = new SqlCommandBuilder(_dataAdapter);

        _dataAdapter.Update(_dataTable);
        cm.Refresh();
        MessageBox.Show("Edited Successfully !", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Information);
        labelText.Text = (cm.Position + 1) + " / " + (_dataTable.Rows.Count);
    }
}
