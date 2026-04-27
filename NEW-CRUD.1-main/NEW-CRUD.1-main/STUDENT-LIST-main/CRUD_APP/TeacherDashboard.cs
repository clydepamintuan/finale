using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;

using MySql.Data.MySqlClient;

namespace CRUD_APP
{
    public partial class TeacherDashboard : Form
    {

        string connectionString = "server=localhost;database=finales_db;uid=root;pwd=;";

        public TeacherDashboard()
        {
            InitializeComponent();
        }

        private void TeacherDashboard_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }


        private void LoadStudents()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    MessageBox.Show("Connected to MySQL!");

                    string query = "SELECT * FROM students";

                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    MessageBox.Show("Rows: " + dt.Rows.Count);

                    dgvStudents.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtName.Text = dgvStudents.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                txtSubject.Text = dgvStudents.Rows[e.RowIndex].Cells["Subject"].Value.ToString();
                txtGrade.Text = dgvStudents.Rows[e.RowIndex].Cells["Grade"].Value.ToString();
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
                return;

            int studentID = Convert.ToInt32(dgvStudents.CurrentRow.Cells["StudentID"].Value);

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "UPDATE students SET Grade=@Grade WHERE StudentID=@StudentID";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Grade", txtGrade.Text);
                cmd.Parameters.AddWithValue("@StudentID", studentID);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Grade updated!");
            LoadStudents();
        }
    }
}



