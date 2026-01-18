using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace class_management_system
{
    public partial class Fee : Form
    {
        public Fee()
        {
            InitializeComponent();
        }

        Database db = new Database();

        private void button7_Click(object sender, EventArgs e)
        {
            int studentId = Convert.ToInt32(textBox2.Text); // Get the student ID from the TextBox

            if (!StudentExists(studentId))
            {
                MessageBox.Show("Student ID does not exist.");
                return;
            }

            decimal feeAmount;
            if (!decimal.TryParse(textBox1.Text, out feeAmount))
            {
                MessageBox.Show("Please enter a valid fee amount.");
                return;
            }

            string paymentMethod = string.Empty;
            if (checkBox1.Checked)
                paymentMethod = "Cash";
            else if (checkBox2.Checked)
                paymentMethod = "Bank Transfer";
            else
            {
                MessageBox.Show("Please select a payment method.");
                return;
            }

            string feeSql = "INSERT INTO fees (student_id, amount, payment_method) VALUES (@student_id, @amount, @payment_method)";

            using (var con = db.GetConnection())
            {
                con.Open();
                using (var cmd = new MySqlCommand(feeSql, con))
                {
                    cmd.Parameters.AddWithValue("@student_id", studentId);
                    cmd.Parameters.AddWithValue("@amount", feeAmount);
                    cmd.Parameters.AddWithValue("@payment_method", paymentMethod);

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Fee added successfully.");

                        // Add subjects to student_subjects table if selected
                        foreach (var item in new[] { checkBox6, checkBox3, checkBox5, checkBox4 })
                        {
                            if (item.Checked)
                            {
                                string subjectName = item.Text;

                                // Check if the student already has this subject
                                if (SubjectAlreadyAssigned(studentId, subjectName))
                                {
                                    MessageBox.Show($"The student already has {subjectName}.");
                                    continue;
                                }

                                // Get the subject ID from the subjects table
                                string subjectSql = "SELECT subject_id FROM subjects WHERE subject_name = @subject_name";
                                using (var cmdSubject = new MySqlCommand(subjectSql, con))
                                {
                                    cmdSubject.Parameters.AddWithValue("@subject_name", subjectName);
                                    int subjectId = Convert.ToInt32(cmdSubject.ExecuteScalar());

                                    // Insert the student-subject relationship into student_subjects
                                    string insertSubjectSql = "INSERT INTO student_subjects (student_id, subject_id) VALUES (@student_id, @subject_id)";
                                    using (var cmdInsertSubject = new MySqlCommand(insertSubjectSql, con))
                                    {
                                        cmdInsertSubject.Parameters.AddWithValue("@student_id", studentId);
                                        cmdInsertSubject.Parameters.AddWithValue("@subject_id", subjectId);
                                        cmdInsertSubject.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        MessageBox.Show("Subjects added to student successfully.");
                    }
                    else
                    {
                        MessageBox.Show("Error adding fee.");
                    }
                }
            }
        }

        // Method to check if the student_id exists in the students table
        private bool StudentExists(int studentId)
        {
            string query = "SELECT COUNT(*) FROM students WHERE student_id = @student_id";
            using (var con = db.GetConnection())
            {
                con.Open();
                using (var cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@student_id", studentId);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        // Method to check if the subject is already assigned to the student
        private bool SubjectAlreadyAssigned(int studentId, string subjectName)
        {
            string query = "SELECT COUNT(*) FROM student_subjects " +
                           "JOIN subjects ON student_subjects.subject_id = subjects.subject_id " +
                           "WHERE student_subjects.student_id = @student_id AND subjects.subject_name = @subject_name";

            using (var con = db.GetConnection())
            {
                con.Open();
                using (var cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@student_id", studentId);
                    cmd.Parameters.AddWithValue("@subject_name", subjectName);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            // Updated query with parameterized SQL
            string sql = "SELECT * FROM fees WHERE student_id = @student_id";

            using (var con = db.GetConnection())
            {
                con.Open();
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(sql, con))
                {
                    // Add the parameter for the student ID
                    adapter.SelectCommand.Parameters.AddWithValue("@student_id", textBox2.Text);

                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // Set the DataGridView's data source to the result
                    dataGridView1.DataSource = dataTable;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Addstudent addStudent = new Addstudent();
            addStudent.Show();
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
            Fee fee=new Fee();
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
