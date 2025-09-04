using System;
using System.Windows.Forms;

namespace EventTicketingSystem.Views
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // For this academic project, we use a simple hardcoded username and password.
            // A real-world application would check against a database.
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (username == "admin" && password == "123")
            {
                // If login is successful, set the DialogResult to OK
                // This tells Program.cs that the login was successful.
                this.DialogResult = DialogResult.OK;
                this.Close(); // Close the login form
            }
            else
            {
                // If login fails, show an error message
                MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear(); // Clear the password field
                txtUsername.Focus(); // Set focus back to the username field
            }
        }
    }
}

