using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ContactsForm
{
    public partial class frmLogin : Form
    {
        string userName_loginForm = "hossein"; // نام کاربری مجاز برای وزود
        string password_loginForm = "1382"; // رمز عبور مجاز برای ورود
        int tryToLoginLimit = 3; // محدودیت تعداد تلاش ها برای ورود

        public frmLogin()
        {
            InitializeComponent();
        }

        private void txtPassword_loginForm_TextChanged(object sender, EventArgs e)
        {
            txtPassword_loginForm.UseSystemPasswordChar = true; // مخفی کردن رمز در تکست باکس به صورت دیفالت
        }

        private void chkBoxShowPass_CheckedChanged(object sender, EventArgs e)
        {
            // بررسی اینکه اگر چک باکس انتخاب نشده بود رمز رو نمایش نده و در غیر این صورت نمایش بده
            if (!chkBoxShowPass.Checked)
            {
                txtPassword_loginForm.UseSystemPasswordChar = true;
            }
            else
            {
                txtPassword_loginForm.UseSystemPasswordChar = false;
            }
        }

        private void btnLogin_MouseEnter(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.Teal; // رویداد هاور دکمه ورود
        }

        private void btnLogin_MouseLeave(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.DeepSkyBlue; // رویداد از هاور در اومدن دکمه ورود
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // شرط اینکه اگر یوزرنیم یا حتی پسورد یکیشون اشتباه بود وارد نشه کاربر و پیغام خطا بده
            if (txtUserName_loginForm.Text != userName_loginForm || txtPassword_loginForm.Text != password_loginForm)
            {
                MessageBox.Show("نام کاربری یا رمز عبور شما اشتباه است!", "خطای ورود!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tryToLoginLimit--;
                txtUserName_loginForm.Text = "";
                txtPassword_loginForm.Text = "";
                txtUserName_loginForm.Focus();

                if (tryToLoginLimit == 0) // شرط اینکه اگر بیشتر از 3 بار اشتباه زد رمز رو دیگه نتونه وارد بشه
                {
                    MessageBox.Show("شما بیش از حد مجاز برای ورود تلاش کردید و دیگر اجازه دسترسی ندارید!", "اخطار!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                }

            }
            else
            {
                // اگر نام کاربری و رمز رو درست زد این بخش اجرا میشه
                MessageBox.Show("با موفقیت وارد شدید!");
                Form1 contactsForm = new Form1();

                contactsForm.Show(); // نمایش فرم ثبت نام کارمندان
                this.Hide(); // مخفی کردن فرم ورود بعد از نمایش فرم بالا
            }
        }
    }
}
