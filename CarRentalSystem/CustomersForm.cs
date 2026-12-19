using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;

namespace CarRentalSystem
{
    public partial class CustomersForm : Form
    {
        private int selectedId = 0;

        public CustomersForm()
        {
            InitializeComponent();
        }

        private void CustomersForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                dgvCustomers.DataSource = Database.GetTable(
                    "SELECT CustomerId, FullName, Phone, LicenseNo FROM Customers ORDER BY CustomerId DESC");
                dgvCustomers.Columns["CustomerId"].Visible = false;
                dgvCustomers.Columns["FullName"].HeaderText = "Ad Soyad";
                dgvCustomers.Columns["Phone"].HeaderText = "Telefon";
                dgvCustomers.Columns["LicenseNo"].HeaderText = "Sürücülük vəsiqəsi №";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müştərilər yüklənmədi:\n" + ex.Message, "Xəta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            selectedId = 0;
            txtName.Clear();
            txtPhone.Clear();
            txtLicense.Clear();
            dgvCustomers.ClearSelection();
        }

        private bool CheckInputs()
        {
            if (txtName.Text.Trim() == "" || txtLicense.Text.Trim() == "")
            {
                MessageBox.Show("Ad Soyad və vəsiqə nömrəsi boş ola bilməz.");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!CheckInputs()) return;
            try
            {
                Database.Execute(
                    "INSERT INTO Customers (FullName, Phone, LicenseNo) VALUES (@n, @p, @l)",
                    new SqlParameter("@n", txtName.Text.Trim()),
                    new SqlParameter("@p", txtPhone.Text.Trim()),
                    new SqlParameter("@l", txtLicense.Text.Trim()));
                LoadCustomers();
                ClearInputs();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Bu vəsiqə nömrəsi artıq qeydiyyatdadır.");
                else
                    MessageBox.Show("Xəta:\n" + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Əvvəlcə cədvəldən bir müştəri seçin.");
                return;
            }
            if (!CheckInputs()) return;
            try
            {
                Database.Execute(
                    "UPDATE Customers SET FullName=@n, Phone=@p, LicenseNo=@l WHERE CustomerId=@id",
                    new SqlParameter("@n", txtName.Text.Trim()),
                    new SqlParameter("@p", txtPhone.Text.Trim()),
                    new SqlParameter("@l", txtLicense.Text.Trim()),
                    new SqlParameter("@id", selectedId));
                LoadCustomers();
                ClearInputs();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Bu vəsiqə nömrəsi başqa müştəridə var.");
                else
                    MessageBox.Show("Xəta:\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Əvvəlcə cədvəldən bir müştəri seçin.");
                return;
            }
            if (MessageBox.Show("Bu müştəri silinsin?", "Təsdiq",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                Database.Execute("DELETE FROM Customers WHERE CustomerId=@id",
                    new SqlParameter("@id", selectedId));
                LoadCustomers();
                ClearInputs();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("Bu müştərinin kirayə tarixçəsi var, ona görə silinə bilməz.");
                else
                    MessageBox.Show("Xəta:\n" + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(row.Cells["CustomerId"].Value);
            txtName.Text = row.Cells["FullName"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            txtLicense.Text = row.Cells["LicenseNo"].Value.ToString();
        }
    }
}