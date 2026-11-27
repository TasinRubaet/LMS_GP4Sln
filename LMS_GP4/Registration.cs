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
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }

        private void lbl_reg_pass2_err2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (txt_name.Text == "")
            {
                lbl_reg_name_err.Visible = true;

            }
            else
            {
                lbl_reg_name_err.Visible = false;
            }
            if (txt_email.Text == "")
            {
                lbl_reg_email_err.Visible = true;

            }
            else
            {
                lbl_reg_email_err.Visible = false;
            }
            if (txt_pass1.Text == "")
            {
                lbl_reg_pass_err.Visible = true;
            }
            else
            {
                lbl_reg_pass_err.Visible = false;
            }
            if (txt_pass2.Text == "")
            {
                lbl_reg_pass2_err.Visible = true;
            }
            else
            {
                lbl_reg_pass2_err.Visible = false;
            }
            if (txt_mob.Text == "")
            {
                lbl_reg_mob_err2.Visible = false;
                lbl_reg_mob_err.Visible = true;
            }
            else
            {
                lbl_reg_mob_err.Visible = false;
            }
            if (lbl_reg_mob_err.Visible==false && txt_mob.TextLength!=11)
            {
                lbl_reg_mob_err.Visible = false;
                lbl_reg_mob_err2.Visible = true;
            }
            else
            {
                lbl_reg_mob_err2.Visible = false;
            }
            if (com_user.Text == "")
            {
                lbl_reg_user_err.Visible = true;
            }
            else
            {
                lbl_reg_user_err.Visible = false;
            }
            if (txt_pass1.Text != txt_pass2.Text)
            {
                lbl_reg_pass2_err.Visible = false;
                lbl_reg_pass2_err2.Visible = true;
            }
            else
            {
                lbl_reg_pass2_err2.Visible = false;
            }

            if(lbl_reg_name_err.Visible== false && lbl_reg_email_err.Visible== false && lbl_reg_mob_err.Visible== false && lbl_reg_mob_err2.Visible== false && lbl_reg_pass_err.Visible== false && lbl_reg_pass2_err.Visible== false && lbl_reg_mob_err2.Visible==false && lbl_reg_user_err.Visible==false && lbl_pas_char.Visible== false)
            {
                MessageBox.Show("Registration Successful");
                this.Hide();
                frm_login login = new frm_login();
                login.Show();
            }
        }

        private void txt_pass1_MouseClick(object sender, MouseEventArgs e)
        {
            if (lbl_reg_pass_err.Visible == false)
            {
                lbl_pas_char.Visible = true;
            }
            else
            {
                lbl_pas_char.Visible = false;
            }
        }

        private void txt_pass1_TextChanged(object sender, EventArgs e)
        {
            lbl_reg_pass_err.Visible = false;
            if (txt_pass1.TextLength < 8)
            {
                lbl_pas_char.Visible = true;
            }
            else
            {
                lbl_pas_char.Visible = false;
            }
        }
    }
}
