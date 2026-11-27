namespace LMS_GP4
{
    partial class Registration
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Registration));
            this.lbl_Name = new System.Windows.Forms.Label();
            this.lbl_age = new System.Windows.Forms.Label();
            this.lbl_mob = new System.Windows.Forms.Label();
            this.lbl_user = new System.Windows.Forms.Label();
            this.txt_name = new System.Windows.Forms.TextBox();
            this.txt_email = new System.Windows.Forms.TextBox();
            this.txt_mob = new System.Windows.Forms.TextBox();
            this.btn_reg = new System.Windows.Forms.Button();
            this.com_user = new System.Windows.Forms.ComboBox();
            this.txt_pass2 = new System.Windows.Forms.TextBox();
            this.txt_pass1 = new System.Windows.Forms.TextBox();
            this.lbl_pass2 = new System.Windows.Forms.Label();
            this.lbl_pass = new System.Windows.Forms.Label();
            this.lbl_reg_name_err = new System.Windows.Forms.Label();
            this.lbl_reg_email_err = new System.Windows.Forms.Label();
            this.lbl_reg_mob_err = new System.Windows.Forms.Label();
            this.lbl_reg_user_err = new System.Windows.Forms.Label();
            this.lbl_reg_pass_err = new System.Windows.Forms.Label();
            this.lbl_reg_pass2_err = new System.Windows.Forms.Label();
            this.lbl_reg_pass2_err2 = new System.Windows.Forms.Label();
            this.lbl_reg_mob_err2 = new System.Windows.Forms.Label();
            this.lbl_pas_char = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_Name
            // 
            this.lbl_Name.AutoSize = true;
            this.lbl_Name.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Name.Location = new System.Drawing.Point(64, 65);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Size = new System.Drawing.Size(76, 25);
            this.lbl_Name.TabIndex = 0;
            this.lbl_Name.Text = "Name";
            // 
            // lbl_age
            // 
            this.lbl_age.AutoSize = true;
            this.lbl_age.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_age.Location = new System.Drawing.Point(64, 117);
            this.lbl_age.Name = "lbl_age";
            this.lbl_age.Size = new System.Drawing.Size(74, 25);
            this.lbl_age.TabIndex = 1;
            this.lbl_age.Text = "Email";
            // 
            // lbl_mob
            // 
            this.lbl_mob.AutoSize = true;
            this.lbl_mob.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_mob.Location = new System.Drawing.Point(64, 173);
            this.lbl_mob.Name = "lbl_mob";
            this.lbl_mob.Size = new System.Drawing.Size(182, 25);
            this.lbl_mob.TabIndex = 2;
            this.lbl_mob.Text = "Mobile Number";
            // 
            // lbl_user
            // 
            this.lbl_user.AutoSize = true;
            this.lbl_user.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_user.Location = new System.Drawing.Point(64, 224);
            this.lbl_user.Name = "lbl_user";
            this.lbl_user.Size = new System.Drawing.Size(146, 25);
            this.lbl_user.TabIndex = 3;
            this.lbl_user.Text = "Designation";
            // 
            // txt_name
            // 
            this.txt_name.Location = new System.Drawing.Point(181, 68);
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(409, 22);
            this.txt_name.TabIndex = 4;
            // 
            // txt_email
            // 
            this.txt_email.Location = new System.Drawing.Point(181, 120);
            this.txt_email.Name = "txt_email";
            this.txt_email.Size = new System.Drawing.Size(409, 22);
            this.txt_email.TabIndex = 5;
            // 
            // txt_mob
            // 
            this.txt_mob.Location = new System.Drawing.Point(252, 176);
            this.txt_mob.Name = "txt_mob";
            this.txt_mob.Size = new System.Drawing.Size(338, 22);
            this.txt_mob.TabIndex = 6;
            // 
            // btn_reg
            // 
            this.btn_reg.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_reg.Location = new System.Drawing.Point(173, 397);
            this.btn_reg.Name = "btn_reg";
            this.btn_reg.Size = new System.Drawing.Size(335, 40);
            this.btn_reg.TabIndex = 8;
            this.btn_reg.Text = "Register";
            this.btn_reg.UseVisualStyleBackColor = true;
            this.btn_reg.Click += new System.EventHandler(this.button1_Click);
            // 
            // com_user
            // 
            this.com_user.FormattingEnabled = true;
            this.com_user.Items.AddRange(new object[] {
            "Member",
            "Librarian",
            "Library assistent"});
            this.com_user.Location = new System.Drawing.Point(252, 229);
            this.com_user.Name = "com_user";
            this.com_user.Size = new System.Drawing.Size(338, 24);
            this.com_user.TabIndex = 9;
            // 
            // txt_pass2
            // 
            this.txt_pass2.Location = new System.Drawing.Point(192, 319);
            this.txt_pass2.Name = "txt_pass2";
            this.txt_pass2.Size = new System.Drawing.Size(398, 22);
            this.txt_pass2.TabIndex = 13;
            // 
            // txt_pass1
            // 
            this.txt_pass1.Location = new System.Drawing.Point(192, 274);
            this.txt_pass1.Name = "txt_pass1";
            this.txt_pass1.Size = new System.Drawing.Size(398, 22);
            this.txt_pass1.TabIndex = 12;
            this.txt_pass1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txt_pass1_MouseClick);
            this.txt_pass1.TextChanged += new System.EventHandler(this.txt_pass1_TextChanged);
            // 
            // lbl_pass2
            // 
            this.lbl_pass2.AutoSize = true;
            this.lbl_pass2.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_pass2.Location = new System.Drawing.Point(64, 316);
            this.lbl_pass2.Name = "lbl_pass2";
            this.lbl_pass2.Size = new System.Drawing.Size(122, 25);
            this.lbl_pass2.TabIndex = 11;
            this.lbl_pass2.Text = "Password";
            // 
            // lbl_pass
            // 
            this.lbl_pass.AutoSize = true;
            this.lbl_pass.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_pass.Location = new System.Drawing.Point(64, 271);
            this.lbl_pass.Name = "lbl_pass";
            this.lbl_pass.Size = new System.Drawing.Size(122, 25);
            this.lbl_pass.TabIndex = 10;
            this.lbl_pass.Text = "Password";
            // 
            // lbl_reg_name_err
            // 
            this.lbl_reg_name_err.AutoSize = true;
            this.lbl_reg_name_err.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_reg_name_err.ForeColor = System.Drawing.Color.Red;
            this.lbl_reg_name_err.Location = new System.Drawing.Point(182, 50);
            this.lbl_reg_name_err.Name = "lbl_reg_name_err";
            this.lbl_reg_name_err.Size = new System.Drawing.Size(82, 16);
            this.lbl_reg_name_err.TabIndex = 14;
            this.lbl_reg_name_err.Text = "Enter name";
            this.lbl_reg_name_err.Visible = false;
            // 
            // lbl_reg_email_err
            // 
            this.lbl_reg_email_err.AutoSize = true;
            this.lbl_reg_email_err.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_reg_email_err.ForeColor = System.Drawing.Color.Red;
            this.lbl_reg_email_err.Location = new System.Drawing.Point(182, 101);
            this.lbl_reg_email_err.Name = "lbl_reg_email_err";
            this.lbl_reg_email_err.Size = new System.Drawing.Size(80, 16);
            this.lbl_reg_email_err.TabIndex = 15;
            this.lbl_reg_email_err.Text = "Enter email";
            this.lbl_reg_email_err.Visible = false;
            // 
            // lbl_reg_mob_err
            // 
            this.lbl_reg_mob_err.AutoSize = true;
            this.lbl_reg_mob_err.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_reg_mob_err.ForeColor = System.Drawing.Color.Red;
            this.lbl_reg_mob_err.Location = new System.Drawing.Point(252, 157);
            this.lbl_reg_mob_err.Name = "lbl_reg_mob_err";
            this.lbl_reg_mob_err.Size = new System.Drawing.Size(141, 16);
            this.lbl_reg_mob_err.TabIndex = 16;
            this.lbl_reg_mob_err.Text = "Enter Mobile number";
            this.lbl_reg_mob_err.Visible = false;
            // 
            // lbl_reg_user_err
            // 
            this.lbl_reg_user_err.AutoSize = true;
            this.lbl_reg_user_err.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_reg_user_err.ForeColor = System.Drawing.Color.Red;
            this.lbl_reg_user_err.Location = new System.Drawing.Point(252, 210);
            this.lbl_reg_user_err.Name = "lbl_reg_user_err";
            this.lbl_reg_user_err.Size = new System.Drawing.Size(122, 16);
            this.lbl_reg_user_err.TabIndex = 17;
            this.lbl_reg_user_err.Text = "Enter designation";
            this.lbl_reg_user_err.Visible = false;
            // 
            // lbl_reg_pass_err
            // 
            this.lbl_reg_pass_err.AutoSize = true;
            this.lbl_reg_pass_err.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_reg_pass_err.ForeColor = System.Drawing.Color.Red;
            this.lbl_reg_pass_err.Location = new System.Drawing.Point(192, 256);
            this.lbl_reg_pass_err.Name = "lbl_reg_pass_err";
            this.lbl_reg_pass_err.Size = new System.Drawing.Size(109, 16);
            this.lbl_reg_pass_err.TabIndex = 18;
            this.lbl_reg_pass_err.Text = "Enter password";
            this.lbl_reg_pass_err.Visible = false;
            // 
            // lbl_reg_pass2_err
            // 
            this.lbl_reg_pass2_err.AutoSize = true;
            this.lbl_reg_pass2_err.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_reg_pass2_err.ForeColor = System.Drawing.Color.Red;
            this.lbl_reg_pass2_err.Location = new System.Drawing.Point(192, 299);
            this.lbl_reg_pass2_err.Name = "lbl_reg_pass2_err";
            this.lbl_reg_pass2_err.Size = new System.Drawing.Size(149, 16);
            this.lbl_reg_pass2_err.TabIndex = 19;
            this.lbl_reg_pass2_err.Text = "Enter password again";
            this.lbl_reg_pass2_err.Visible = false;
            // 
            // lbl_reg_pass2_err2
            // 
            this.lbl_reg_pass2_err2.AutoSize = true;
            this.lbl_reg_pass2_err2.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_reg_pass2_err2.ForeColor = System.Drawing.Color.Red;
            this.lbl_reg_pass2_err2.Location = new System.Drawing.Point(192, 300);
            this.lbl_reg_pass2_err2.Name = "lbl_reg_pass2_err2";
            this.lbl_reg_pass2_err2.Size = new System.Drawing.Size(178, 16);
            this.lbl_reg_pass2_err2.TabIndex = 20;
            this.lbl_reg_pass2_err2.Text = "password does not match";
            this.lbl_reg_pass2_err2.Visible = false;
            this.lbl_reg_pass2_err2.Click += new System.EventHandler(this.lbl_reg_pass2_err2_Click);
            // 
            // lbl_reg_mob_err2
            // 
            this.lbl_reg_mob_err2.AutoSize = true;
            this.lbl_reg_mob_err2.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_reg_mob_err2.ForeColor = System.Drawing.Color.Red;
            this.lbl_reg_mob_err2.Location = new System.Drawing.Point(252, 157);
            this.lbl_reg_mob_err2.Name = "lbl_reg_mob_err2";
            this.lbl_reg_mob_err2.Size = new System.Drawing.Size(176, 16);
            this.lbl_reg_mob_err2.TabIndex = 21;
            this.lbl_reg_mob_err2.Text = "Enter Valid Mobile number";
            this.lbl_reg_mob_err2.Visible = false;
            // 
            // lbl_pas_char
            // 
            this.lbl_pas_char.AutoSize = true;
            this.lbl_pas_char.Font = new System.Drawing.Font("Verdana", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_pas_char.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.lbl_pas_char.Location = new System.Drawing.Point(192, 256);
            this.lbl_pas_char.Name = "lbl_pas_char";
            this.lbl_pas_char.Size = new System.Drawing.Size(191, 16);
            this.lbl_pas_char.TabIndex = 22;
            this.lbl_pas_char.Text = "Enter 8 character password";
            this.lbl_pas_char.Visible = false;
            // 
            // Registration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(673, 479);
            this.Controls.Add(this.lbl_pas_char);
            this.Controls.Add(this.lbl_reg_mob_err2);
            this.Controls.Add(this.lbl_reg_pass2_err2);
            this.Controls.Add(this.lbl_reg_pass2_err);
            this.Controls.Add(this.lbl_reg_pass_err);
            this.Controls.Add(this.lbl_reg_user_err);
            this.Controls.Add(this.lbl_reg_mob_err);
            this.Controls.Add(this.lbl_reg_email_err);
            this.Controls.Add(this.lbl_reg_name_err);
            this.Controls.Add(this.txt_pass2);
            this.Controls.Add(this.txt_pass1);
            this.Controls.Add(this.lbl_pass2);
            this.Controls.Add(this.lbl_pass);
            this.Controls.Add(this.com_user);
            this.Controls.Add(this.btn_reg);
            this.Controls.Add(this.txt_mob);
            this.Controls.Add(this.txt_email);
            this.Controls.Add(this.txt_name);
            this.Controls.Add(this.lbl_user);
            this.Controls.Add(this.lbl_mob);
            this.Controls.Add(this.lbl_age);
            this.Controls.Add(this.lbl_Name);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Registration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registration";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Name;
        private System.Windows.Forms.Label lbl_age;
        private System.Windows.Forms.Label lbl_mob;
        private System.Windows.Forms.Label lbl_user;
        private System.Windows.Forms.TextBox txt_name;
        private System.Windows.Forms.TextBox txt_email;
        private System.Windows.Forms.TextBox txt_mob;
        private System.Windows.Forms.Button btn_reg;
        private System.Windows.Forms.ComboBox com_user;
        private System.Windows.Forms.TextBox txt_pass2;
        private System.Windows.Forms.TextBox txt_pass1;
        private System.Windows.Forms.Label lbl_pass2;
        private System.Windows.Forms.Label lbl_pass;
        private System.Windows.Forms.Label lbl_reg_name_err;
        private System.Windows.Forms.Label lbl_reg_email_err;
        private System.Windows.Forms.Label lbl_reg_mob_err;
        private System.Windows.Forms.Label lbl_reg_user_err;
        private System.Windows.Forms.Label lbl_reg_pass_err;
        private System.Windows.Forms.Label lbl_reg_pass2_err;
        private System.Windows.Forms.Label lbl_reg_pass2_err2;
        private System.Windows.Forms.Label lbl_reg_mob_err2;
        private System.Windows.Forms.Label lbl_pas_char;
    }
}