using System;
using System.Data;
using System.Windows.Forms;
using BusinessLayer;
using ProjectLogic_BL_;
using System.Diagnostics;
using System.Drawing;

namespace ContactsWF_PL_
{
    public partial class frmAddUpdate : Form
    {
        public enum enMode { eAddMode = 0, eUpdateMode = 1 };
        private enMode _Mode;

        private int _ContactID;
        private clsContact _Contact;
        public frmAddUpdate(int ContactID)
        {
            InitializeComponent();

            _ContactID = ContactID;

            if (_ContactID == -1)
            {
                _Mode = enMode.eAddMode;
            }
            else
            {
                _Mode = enMode.eUpdateMode;
            }
        }

        private void _Load()
        {
            _FillComoboxCountry();
            //cbCountry.Text = cbCountry.Items[0].ToString();
            cbCountry.SelectedIndex = 0;

            if (_Mode == enMode.eAddMode)
            {
                lblMode.Text = "Add New Contact";
                _Contact = new clsContact();
                return;
            }

            _Contact = clsContact.Find(_ContactID);

            if (_Contact == null)
            {
                MessageBox.Show($"This Form Will be Closed Because No Contact With ID : {_ContactID} ");
                this.Close();
                return;
            }


            lblMode.Text = "Edit Contact ID = " + _ContactID;
            lblContactID.Text = _ContactID.ToString();
            txtFirstName.Text = _Contact.FirstName;
            txtLastName.Text = _Contact.LastName;
            txtEmail.Text = _Contact.Email;
            txtPhone.Text = _Contact.Phone;
            txtAddress.Text = _Contact.Address;
            dtpDateOfBirth.Value = _Contact.DateOfBirth;
            if (_Contact.ImagePath != "")
            {
                //pbImage.Image = Image.FromFile(_Contact.ImagePath);
                pbImage.Load(_Contact.ImagePath);
            }
            else
            {
                pbImage.Image = null;
            }

            //llRemove.Visible = true;
            llRemove.Visible = (_Contact.ImagePath != "");
            //cbCountry.Text = clsCountries.Find(_Contact.CountryID).CountryName.ToString();
            cbCountry.SelectedIndex = cbCountry.FindString(clsCountries.Find(_Contact.CountryID).CountryName);
        }

        private void _FillComoboxCountry()
        {
            DataTable Countries = clsCountries.GetAllCountries();

            foreach (DataRow Row in Countries.Rows)
            {
                cbCountry.Items.Add(Row["CountryName"]);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            _Contact.FirstName = txtFirstName.Text;
            _Contact.LastName = txtLastName.Text;
            _Contact.Email = txtEmail.Text;
            _Contact.Phone = txtPhone.Text;
            _Contact.Address = txtAddress.Text;
            _Contact.DateOfBirth = dtpDateOfBirth.Value;

            _Contact.CountryID = clsCountries.FindByName(cbCountry.Text).CountryID;

            if (pbImage.ImageLocation != null)
                _Contact.ImagePath = pbImage.ImageLocation;
            else
                _Contact.ImagePath = "";

            if (_Contact.Save())
            {
                MessageBox.Show("Contact Saved Successfully", "Successfully", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Data is Not Saved Successfully!", "Faild",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            _Mode = enMode.eUpdateMode;
            lblMode.Text = "Edit Contact ID = " + _Contact.ContactID;
            lblContactID.Text = _Contact.ContactID.ToString();
        }

        private void frmAddUpdate_Load(object sender, EventArgs e)
        {
            _Load();
        }
            
        

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        private void llputImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //ofd.Title = "Image Contact";
            openFileDialog1.Filter = "Image Files | *.jpg; *.png; *.jpeg; *.gif; *.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                //pbImage.Image = new Bitmap(ofd.FileName);
                //_Contact.ImagePath = ofd.FileName;
                string SelectedFilePath = openFileDialog1.FileName;
                pbImage.Load(SelectedFilePath);
            }
           
        }

        private void llRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbImage.ImageLocation = null;
            llRemove.Visible = false;
        }

        private void txtBoxes_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            TextBox txtBox = (TextBox)sender;

            if (string.IsNullOrWhiteSpace(txtBox.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtBox, "Fill and Should be a Text!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtBox, "");
            }
        }

        private void txtPhone_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!double.TryParse(txtPhone.Text, out double NumberPhone))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPhone, "Entre Number Phone!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPhone, "");
            }
        }

        private void dtpDateOfBirth_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (dtpDateOfBirth.Value > DateTime.Now)
            {
                e.Cancel = true;
                errorProvider1.SetError(dtpDateOfBirth, "The Date is higher than Now Date!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(dtpDateOfBirth, "");
            }
        }

        private void txtEmail_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || (!txtEmail.Text.Contains("@gmail.com")))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "example@gmail.com");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtEmail, "");
            }
        }
    }
}
