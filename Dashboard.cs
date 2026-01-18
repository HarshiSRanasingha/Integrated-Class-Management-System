using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace class_management_system
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Addstudent addStudentForm = new Addstudent();
            addStudentForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Staff staffForm = new Staff();
            staffForm.Show();
            this.Hide();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Fee feeForm = new Fee();
            feeForm.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Attendance attendance = new Attendance();
            attendance.Show();
            this.Hide();
            this.Hide();

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
           
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void panel1_Paint(object sender, MouseEventArgs e)
        {
 
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            Addstudent addstudent = new Addstudent();
            addstudent.Show();
            this.Hide();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {
            Staff sft = new Staff();
            sft.Show();
            this.Hide();
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {
            Attendance attend = new Attendance();
            attend.Show();
            this.Hide();
        }
    }
}
