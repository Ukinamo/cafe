using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MYCAFE
{
    public partial class NewPassword : Form
    {
        private string connectionString = "server=localhost;database=micafe;uid=root;pwd=;";
        public NewPassword()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text;
            string newpassword = txtNpassword.Text;
            string conpassword = txtCpassword.Text;
            string query = "UPDATE users SET password = @newPassword WHERE email = @email";

            if (string.IsNullOrWhiteSpace(newpassword) && string.IsNullOrWhiteSpace(conpassword))
            {
                MessageBox.Show("Please fill out both password fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (newpassword != conpassword)
            {
                MessageBox.Show("Password do not match.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@NewPassword", newpassword);
                        cmd.Parameters.AddWithValue("@email", email);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Password updated successfuly.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        }
                        else
                        {
                            MessageBox.Show("Failed to update passwod, Please try again.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
              
            }
        }
    }
}
