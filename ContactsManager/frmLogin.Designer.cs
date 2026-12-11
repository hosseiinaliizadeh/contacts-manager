namespace ContactsForm
{
    partial class frmLogin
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
            this.chkBoxShowPass = new System.Windows.Forms.CheckBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.txtPassword_loginForm = new System.Windows.Forms.TextBox();
            this.lblPassword_loginForm = new System.Windows.Forms.Label();
            this.txtUserName_loginForm = new System.Windows.Forms.TextBox();
            this.lblUserName_loginForm = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // chkBoxShowPass
            // 
            this.chkBoxShowPass.AutoSize = true;
            this.chkBoxShowPass.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkBoxShowPass.Location = new System.Drawing.Point(38, 125);
            this.chkBoxShowPass.Name = "chkBoxShowPass";
            this.chkBoxShowPass.Size = new System.Drawing.Size(62, 20);
            this.chkBoxShowPass.TabIndex = 12;
            this.chkBoxShowPass.Text = "نمایش";
            this.chkBoxShowPass.UseVisualStyleBackColor = true;
            this.chkBoxShowPass.CheckedChanged += new System.EventHandler(this.chkBoxShowPass_CheckedChanged);
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnLogin.Location = new System.Drawing.Point(116, 152);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(114, 35);
            this.btnLogin.TabIndex = 11;
            this.btnLogin.Text = "ورود";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            this.btnLogin.MouseEnter += new System.EventHandler(this.btnLogin_MouseEnter);
            this.btnLogin.MouseLeave += new System.EventHandler(this.btnLogin_MouseLeave);
            // 
            // txtPassword_loginForm
            // 
            this.txtPassword_loginForm.Location = new System.Drawing.Point(116, 124);
            this.txtPassword_loginForm.Name = "txtPassword_loginForm";
            this.txtPassword_loginForm.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtPassword_loginForm.Size = new System.Drawing.Size(186, 22);
            this.txtPassword_loginForm.TabIndex = 10;
            this.txtPassword_loginForm.TextChanged += new System.EventHandler(this.txtPassword_loginForm_TextChanged);
            // 
            // lblPassword_loginForm
            // 
            this.lblPassword_loginForm.AutoSize = true;
            this.lblPassword_loginForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword_loginForm.Location = new System.Drawing.Point(313, 127);
            this.lblPassword_loginForm.Name = "lblPassword_loginForm";
            this.lblPassword_loginForm.Size = new System.Drawing.Size(59, 16);
            this.lblPassword_loginForm.TabIndex = 9;
            this.lblPassword_loginForm.Text = "رمز عبور";
            // 
            // txtUserName_loginForm
            // 
            this.txtUserName_loginForm.Location = new System.Drawing.Point(116, 96);
            this.txtUserName_loginForm.Name = "txtUserName_loginForm";
            this.txtUserName_loginForm.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtUserName_loginForm.Size = new System.Drawing.Size(185, 22);
            this.txtUserName_loginForm.TabIndex = 8;
            // 
            // lblUserName_loginForm
            // 
            this.lblUserName_loginForm.AutoSize = true;
            this.lblUserName_loginForm.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblUserName_loginForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName_loginForm.Location = new System.Drawing.Point(312, 99);
            this.lblUserName_loginForm.Name = "lblUserName_loginForm";
            this.lblUserName_loginForm.Size = new System.Drawing.Size(66, 16);
            this.lblUserName_loginForm.TabIndex = 7;
            this.lblUserName_loginForm.Text = "نام کابری";
            // 
            // frmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ContactsForm.Properties.Resources.data_security_systems_computer_with_locked_padlock_for_protect_crime_by_an_anonymous_hacker_internet_and_data_network_technology_background_cyber_security_concept_free_photo;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(620, 279);
            this.Controls.Add(this.chkBoxShowPass);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.txtPassword_loginForm);
            this.Controls.Add(this.lblPassword_loginForm);
            this.Controls.Add(this.txtUserName_loginForm);
            this.Controls.Add(this.lblUserName_loginForm);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmLogin";
            this.ShowIcon = false;
            this.Text = "فرم ورود";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chkBoxShowPass;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.TextBox txtPassword_loginForm;
        private System.Windows.Forms.Label lblPassword_loginForm;
        private System.Windows.Forms.TextBox txtUserName_loginForm;
        private System.Windows.Forms.Label lblUserName_loginForm;
    }
}