using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LMS_GP4
{
    public partial class frm_login : Form
    {
        public frm_login()
        {
            InitializeComponent();
        }

        private void txt_pass_TextChanged(object sender, EventArgs e)
        {
            
           
        }

        private void txt_uname_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void txt_pass_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void btn_signin_Click(object sender, EventArgs e)
        {
            if (txt_uname.Text == "admin" && txt_pass.Text == "admin")
            {
                this.Hide();
                Registration rg= new Registration();
                rg.Show();
            }
            else if(txt_uname.Text == "")
            {
                lbl_uname_err.Visible = true;
            }
            else if (txt_pass.Text == "")
            {
                lbl_pass_err.Visible = true;
            }
            else
            {
                MessageBox.Show("Wrong username or password");
            }
           
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void lbl_uname_err_Click(object sender, EventArgs e)
        {
            
        }

        private void txt_uname_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_uname_MouseClick(object sender, MouseEventArgs e)
        {
            if (txt_uname.Text == "UserName")
            {
                txt_uname.Clear();
            }
        }

        private void txt_pass_MouseClick(object sender, MouseEventArgs e)
        {
            if (txt_pass.Text == "Password")
            {
                txt_pass.Clear();
                txt_pass.PasswordChar = '*';
            }
        }

        private void frm_login_Load(object sender, EventArgs e)
        {

        }
    }
}
