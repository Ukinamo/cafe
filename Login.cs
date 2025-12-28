using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MYCAFE
{
    public partial class Login : Form
    {
        private string connectionString = "server=localhost;database=micafe;uid=root;pwd=;";
        public Login()
        {
            InitializeComponent();
        }

        private void forgetpassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            NewPassword newPassword = new NewPassword();
            newPassword.Show();
            this.Hide();
        }

        private void btnSignUP_Click(object sender, EventArgs e)
        {
            Signup signup = new Signup();
            signup.Show();
            this.Hide();
        }

        private void chkPassword_CheckedChanged(object sender, EventArgs e)
        {
            if(chkPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }   
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using(MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM users WHERE email = @email AND password = @password";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("email", txtemail.Text);
                        cmd.Parameters.AddWithValue("password", txtPassword.Text);

                        int result = cmd.ExecuteNonQuery();
                        MessageBox.Show(result.ToString());
                        if (result > 0)
                        {
                            MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Mainform mainform = new Mainform();
                            mainform.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtemail_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
