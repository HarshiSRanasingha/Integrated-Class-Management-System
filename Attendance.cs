using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace class_management_system
{
    public partial class Attendance : Form
    {
        public Attendance()
        {
            InitializeComponent();
        }

        Database db = new Database();

        private void button7_Click(object sender, EventArgs e)
        {
            // Updated query with parameterized SQL
            string sql = "SELECT * FROM students WHERE student_id = @student_id";

            using (var con = db.GetConnection())
            {
                con.Open();
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(sql, con))
                {
                    // Add the parameter for the student ID
                    adapter.SelectCommand.Parameters.AddWithValue("@student_id", textBox1.Text);

                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // Set the DataGridView's data source to the result
                    dataGridView2.DataSource = dataTable;
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void Attendance_Load(object sender, EventArgs e)
        {

        }
    }
}
