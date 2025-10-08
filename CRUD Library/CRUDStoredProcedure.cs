using System.Data;
using System.Data.SqlClient;

namespace CRUD_Library;
public partial class CRUDStoredProcedure : Form
{
    SqlConnection cn = new SqlConnection("Data Source=RAMEZALEEM\\TRAINEE;Initial Catalog=SqlWindowsForms_Library;Integrated Security=True;TrustServerCertificate=True;");
    SqlCommand _command;
    SqlDataAdapter _dataAdapter;
    DataTable _dataTable = new DataTable();

    public CRUDStoredProcedure ()
    {
        InitializeComponent();
        FillDataGridView();
    }

    void FillDataGridView ()
    {
        _dataTable.Clear();
        _command = new SqlCommand("ReadBooks", cn);
        _command.CommandType = CommandType.StoredProcedure;
        _dataAdapter = new SqlDataAdapter(_command);
        _dataAdapter.Fill(_dataTable);
        this.dataGridView1.DataSource = _dataTable;
    }

    private void panel1_Paint ( object sender, PaintEventArgs e )
    {

    }

    private void CRUDStoredProcedure_Load ( object sender, EventArgs e )
    {

    }

    private void label8_Click ( object sender, EventArgs e )
    {

    }

    private void panel3_Paint ( object sender, PaintEventArgs e )
    {

    }

    private void panel1_Paint_1 ( object sender, PaintEventArgs e )
    {

    }

    private void addBtn_Click ( object sender, EventArgs e )
    {
        _command = new SqlCommand("CreateBook", cn);
        _command.CommandType = CommandType.StoredProcedure;

        SqlParameter[] sqlParameters = new SqlParameter[5];
        sqlParameters[0] = new SqlParameter("@Id", SqlDbType.Int);
        sqlParameters[0].Value = txtId.Text;

        sqlParameters[1] = new SqlParameter("@Title", SqlDbType.NVarChar, 50);
        sqlParameters[1].Value = txtTitle.Text;

        sqlParameters[2] = new SqlParameter("@Author", SqlDbType.NVarChar, 50);
        sqlParameters[2].Value = txtAuthor.Text;

        sqlParameters[3] = new SqlParameter("@Publish_Date", SqlDbType.DateTime);
        sqlParameters[3].Value = txtDateOfP.Text;

        sqlParameters[4] = new SqlParameter("@Pages_Number", SqlDbType.Int);
        sqlParameters[4].Value = txtNumberOfP.Text;

        _command.Parameters.AddRange(sqlParameters);
        cn.Open();
        _command.ExecuteNonQuery();
        cn.Close();
        MessageBox.Show("Added Successfuly !", "Add", MessageBoxButtons.OK, MessageBoxIcon.Information);

        FillDataGridView();
    }

    private void deleteBtn_Click ( object sender, EventArgs e )
    {
        _command = new SqlCommand("DeleteBook", cn);
        _command.CommandType = CommandType.StoredProcedure;

        SqlParameter sqlParameters = new SqlParameter();
        sqlParameters = new SqlParameter("@Id", SqlDbType.Int);
        sqlParameters.Value = txtId.Text;

        _command.Parameters.Add(sqlParameters);
        cn.Open();
        _command.ExecuteNonQuery();
        cn.Close();
        MessageBox.Show("Deleted Successfuly !", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);

        FillDataGridView();

    }

    private void updateBtn_Click ( object sender, EventArgs e )
    {

        try
        {
            _command = new SqlCommand("UpdateBook", cn);
            _command.CommandType = CommandType.StoredProcedure;

            _command.Parameters.AddWithValue("@Id", int.Parse(txtId.Text));
            _command.Parameters.AddWithValue("@Title", txtTitle.Text);
            _command.Parameters.AddWithValue("@Author", txtAuthor.Text);
            _command.Parameters.AddWithValue("@Publish_Date", DateTime.Parse(txtDateOfP.Text));
            _command.Parameters.AddWithValue("@Pages_Number", int.Parse(txtNumberOfP.Text));

            if (cn.State != ConnectionState.Open)
                cn.Open();

            _command.ExecuteNonQuery();

            MessageBox.Show("Edited Successfully!", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message);
        }
        finally
        {
            if (cn.State == ConnectionState.Open)
                cn.Close();
        }

        FillDataGridView();
    }

    private void dataGridView1_Click ( object sender, EventArgs e )
    {
        if (dataGridView1.CurrentRow != null)
        {
            var row = dataGridView1.CurrentRow;
            txtId.Text = row.Cells["Id"].Value?.ToString() ?? "";
            txtTitle.Text = row.Cells["Title"].Value?.ToString() ?? "";
            txtAuthor.Text = row.Cells["Author"].Value?.ToString() ?? "";
            txtDateOfP.Text = row.Cells["Publish_Date"].Value?.ToString() ?? "";
            txtNumberOfP.Text = row.Cells["Pages_Number"].Value?.ToString() ?? "";

        }
    }
}
