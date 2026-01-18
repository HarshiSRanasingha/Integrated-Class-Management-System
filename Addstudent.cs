using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace class_management_system
{
    public partial class Addstudent : Form
    {
        public Addstudent()
        {
            InitializeComponent();
        }

        Database db = new Database();

        private void button8_Click(object sender, EventArgs e)
        {
            string sql = "INSERT INTO students (student_id, name, address, phone, gender, admission_date) VALUES (@student_id, @name, @address, @phone, @gender, @admission_date);";

            using (var con = db.GetConnection())
            {
                con.Open();
                using (var cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@student_id", textBox1.Text);
                    cmd.Parameters.AddWithValue("@name", textBox2.Text);
                    cmd.Parameters.AddWithValue("@address", textBox3.Text);
                    cmd.Parameters.AddWithValue("@phone", textBox4.Text);
                    cmd.Parameters.AddWithValue("@gender", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@admission_date", dateTimePicker1.Value.ToString("yyyy-MM-dd"));

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("User Added Successfully");
                    }
                    else
                    {
                        MessageBox.Show("Error");
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Addstudent addStudent = new Addstudent();
            addStudent.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Staff staff = new Staff();
            staff.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Fee fee = new Fee();
            fee.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Attendance attendance = new Attendance();
            attendance.Show();
            this.Hide();
        }
    }
}
