using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace UserNamespaceApp
{
    public partial class Form1 : Form
    {
        private readonly Administrator admin;

        public Form1()
        {
            InitializeComponent();
            admin = new Administrator("DefaultAdmin", "admin", "1234");

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string id = txtUsername.Text;
            string pass = txtPassword.Text;

            if (admin.VerifyLogin(id, pass))   
            {
                MessageBox.Show("Login successful!");
            }
            else
            {
                MessageBox.Show("Login failed!");
            }

        }

        private void btnUpdatePass_Click(object sender, EventArgs e)
        {
            string newPass = txtPassword.Text;
            admin.UpdatePassword(newPass);     

            MessageBox.Show("Password updated!");
        }

        private void btnUpdateName_Click(object sender, EventArgs e)
        {
            string newName = txtUsername.Text;
            admin.UpdateAdminName(newName);    

            MessageBox.Show("Admin name updated!");
        }
    }
    }
  