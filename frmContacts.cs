using System;
using System.Windows.Forms;
using ProjectLogic_BL_;


namespace ContactsWF_PL_
{
    public partial class frmContacts : Form
    {
        public frmContacts()
        {
            InitializeComponent();
        }
        private void _GetAllContact()
        {
            dgvContacts.DataSource = clsContact.ListContact();
        }
        private void frmContacts_Load(object sender, EventArgs e)
        {
            _GetAllContact();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddUpdate AddUpdateForm = new frmAddUpdate(-1);
            AddUpdateForm.ShowDialog();
            _GetAllContact();
 
        }

        private void tsmUpdate_Click(object sender, EventArgs e)
        {
            //int ContactID = (int)dgvContacts.Rows[dgvContacts.SelectedCells[0].RowIndex].Cells[0].Value;
            frmAddUpdate AddUpdateFrm = new frmAddUpdate((int)dgvContacts.CurrentRow.Cells[0].Value);
            AddUpdateFrm.ShowDialog();
            _GetAllContact();
        }

        private void tsmDelete_Click(object sender, EventArgs e)
        {
            //int ContactID = (int)dgvContacts.Rows[dgvContacts.SelectedCells[0].RowIndex].Cells[0].Value;
            if(MessageBox.Show("Are you Sure You Want To Delete This Contact?", "Sure",MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (clsContact.DeleteContact((int)dgvContacts.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Contact Deleted Successfully!", "Delete", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _GetAllContact();
                }
                else
                {
                    MessageBox.Show("Contact is Not Deleted.");
                }
            }
        }
    }
}
