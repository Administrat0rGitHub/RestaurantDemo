using RestaurantDemo.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantDemo.AppForms
{
    public partial class AuthorizationForm : Form
    {
        public AuthorizationForm()
        {
            InitializeComponent();
            this.MaximizeBox = false;
        }

        private void LogInLogic()
        {
            Program.currentUser = Program.context.User
                .FirstOrDefault(u => u.Login == loginField.Text && u.Password == passwordField.Text);

            if (Program.currentUser != null)
            {
                Form form = new MainForm();
                form.Show();
                this.Hide();
            }
            else
            {
                MessageManager.ShowErrorMessage("Неверное имя или пароль!");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form form = new MainForm();
            form.Show();
            this.Hide();
        }

        private void logInButton_Click(object sender, EventArgs e)
        {
            LogInLogic();
        }

        private void AuthorizationForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
