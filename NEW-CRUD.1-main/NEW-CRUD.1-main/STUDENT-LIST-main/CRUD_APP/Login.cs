using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_APP
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password");
                return;
            }

            DBConnect db = new DBConnect();

            try
            {
                db.Open();

                string query = "SELECT role FROM users WHERE username=@username AND password=@password";

                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                object result = cmd.ExecuteScalar();

                cmd.Dispose();

                if (result != null)
                {
                    string role = result.ToString();

                    MessageBox.Show("Login Successful!");

                    if (role == "Admin")
                    {
                        Dashboard dashboard = new Dashboard();
                        dashboard.Show();
                    }
                    else if (role == "Teacher")
                    {
                        TeacherDashboard teacher = new TeacherDashboard();
                        teacher.Show();
                    }
                    else
                    {
                        MessageBox.Show("Unknown role");
                    }

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();
            }

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
           
        }
    }
}
