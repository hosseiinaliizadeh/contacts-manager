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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtFName.Text == "" || txtLName.Text == "" || txtPhoneNumber.Text == "")
            {
                MessageBox.Show("لطفا تمام 3 فیلد را پر کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFName.Text = "";
                txtLName.Text = "";
                txtPhoneNumber.Text = "";
                txtFName.Focus();
            }
            else if (txtPhoneNumber.Text[0] != '0' || txtPhoneNumber.Text.Length != 11)
            {
                MessageBox.Show("ba 0 & 11 ragham");
            }
            else
            {
                lstBoxFullNames.Items.Add(txtFName.Text + " " + txtLName.Text);
                lstBoxPhoneNumbers.Items.Add(txtPhoneNumber.Text);
                txtFName.Text = "";
                txtLName.Text = "";
                txtPhoneNumber.Text = "";
                txtFName.Focus();
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                int indxNames = lstBoxFullNames.Items.IndexOf(lstBoxFullNames.SelectedItem);
                lstBoxFullNames.Items.RemoveAt(indxNames);
                lstBoxPhoneNumbers.Items.RemoveAt(indxNames);
            }
            catch (Exception)
            {
                //..
            }

            try
            {
                int indxPhones = lstBoxPhoneNumbers.Items.IndexOf(lstBoxPhoneNumbers.SelectedItem);
                lstBoxFullNames.Items.RemoveAt(indxPhones);
                lstBoxPhoneNumbers.Items.RemoveAt(indxPhones);
            }
            catch (Exception)
            {
                //..
            }
        }
    }
}
