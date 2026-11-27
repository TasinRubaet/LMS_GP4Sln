namespace LMS_GP4
{
    partial class frm_login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_login));
            this.txt_uname = new System.Windows.Forms.TextBox();
            this.txt_pass = new System.Windows.Forms.TextBox();
            this.btn_login = new System.Windows.Forms.Button();
            this.btn_signin = new System.Windows.Forms.Button();
            this.lbl_uname_err = new System.Windows.Forms.Label();
            this.lbl_pass_err = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_uname
            // 
            this.txt_uname.Location = new System.Drawing.Point(62, 203);
            this.txt_uname.Name = "txt_uname";
            this.txt_uname.Size = new System.Drawing.Size(298, 22);
            this.txt_uname.TabIndex = 0;
            this.txt_uname.Text = "UserName";
            this.txt_uname.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txt_uname_MouseClick);
            this.txt_uname.TextChanged += new System.EventHandler(this.txt_uname_TextChanged);
            this.txt_uname.MouseEnter += new System.EventHandler(this.txt_uname_MouseEnter);
            // 
            // txt_pass
            // 
            this.txt_pass.Location = new System.Drawing.Point(65, 259);
            this.txt_pass.Name = "txt_pass";
            this.txt_pass.Size = new System.Drawing.Size(298, 22);
            this.txt_pass.TabIndex = 1;
            this.txt_pass.Text = "Password";
            this.txt_pass.MouseClick += new System.Windows.Forms.MouseEventHandler(this.txt_pass_MouseClick);
            this.txt_pass.TextChanged += new System.EventHandler(this.txt_pass_TextChanged);
            this.txt_pass.MouseEnter += new System.EventHandler(this.txt_pass_MouseEnter);
            // 
            // btn_login
            // 
            this.btn_login.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_login.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_login.ForeColor = System.Drawing.Color.White;
            this.btn_login.Location = new System.Drawing.Point(65, 311);
            this.btn_login.Name = "btn_login";
            this.btn_login.Size = new System.Drawing.Size(294, 34);
            this.btn_login.TabIndex = 2;
            this.btn_login.Text = "Login";
            this.btn_login.UseVisualStyleBackColor = false;
            // 
            // btn_signin
            // 
            this.btn_signin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btn_signin.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_signin.ForeColor = System.Drawing.Color.Black;
            this.btn_signin.Location = new System.Drawing.Point(65, 361);
            this.btn_signin.Name = "btn_signin";
            this.btn_signin.Size = new System.Drawing.Size(294, 34);
            this.btn_signin.TabIndex = 3;
            this.btn_signin.Text = "Sign In";
            this.btn_signin.UseVisualStyleBackColor = false;
            this.btn_signin.Click += new System.EventHandler(this.btn_signin_Click);
            // 
            // lbl_uname_err
            // 
            this.lbl_uname_err.AutoSize = true;
            this.lbl_uname_err.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_uname_err.ForeColor = System.Drawing.Color.Red;
            this.lbl_uname_err.Location = new System.Drawing.Point(62, 228);
            this.lbl_uname_err.Name = "lbl_uname_err";
            this.lbl_uname_err.Size = new System.Drawing.Size(98, 15);
            this.lbl_uname_err.TabIndex = 5;
            this.lbl_uname_err.Text = "Enter user name";
            this.lbl_uname_err.Visible = false;
            this.lbl_uname_err.Click += new System.EventHandler(this.lbl_uname_err_Click);
            // 
            // lbl_pass_err
            // 
            this.lbl_pass_err.AutoSize = true;
            this.lbl_pass_err.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_pass_err.ForeColor = System.Drawing.Color.Red;
            this.lbl_pass_err.Location = new System.Drawing.Point(62, 284);
            this.lbl_pass_err.Name = "lbl_pass_err";
            this.lbl_pass_err.Size = new System.Drawing.Size(92, 15);
            this.lbl_pass_err.TabIndex = 6;
            this.lbl_pass_err.Text = "Enter password";
            this.lbl_pass_err.Visible = false;
            this.lbl_pass_err.Click += new System.EventHandler(this.label1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(99, 27);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(225, 144);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // frm_login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(429, 489);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lbl_pass_err);
            this.Controls.Add(this.lbl_uname_err);
            this.Controls.Add(this.btn_signin);
            this.Controls.Add(this.btn_login);
            this.Controls.Add(this.txt_pass);
            this.Controls.Add(this.txt_uname);
            this.ForeColor = System.Drawing.Color.Black;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ADIN Library";
            this.Load += new System.EventHandler(this.frm_login_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_uname;
        private System.Windows.Forms.TextBox txt_pass;
        private System.Windows.Forms.Button btn_login;
        private System.Windows.Forms.Button btn_signin;
        private System.Windows.Forms.Label lbl_uname_err;
        private System.Windows.Forms.Label lbl_pass_err;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

