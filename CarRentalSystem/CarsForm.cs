using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace CarRentalSystem
{
    public partial class CarsForm : Form
    {
        private int selectedId = 0;

        public CarsForm()
        {
            InitializeComponent();
        }

        private void CarsForm_Load(object sender, EventArgs e)
        {
            LoadCars();
        }

        private void LoadCars()
        {
            try
            {
                dgvCars.DataSource = Database.GetTable(
                    "SELECT CarId, Brand, Model, PlateNo, DailyPrice, IsAvailable FROM Cars ORDER BY CarId DESC");
                dgvCars.Columns["CarId"].Visible = false;
                dgvCars.Columns["Brand"].HeaderText = "Marka";
                dgvCars.Columns["Model"].HeaderText = "Model";
                dgvCars.Columns["PlateNo"].HeaderText = "Nömrə nişanı";
                dgvCars.Columns["DailyPrice"].HeaderText = "Günlük qiymət";
                dgvCars.Columns["IsAvailable"].HeaderText = "Boşdur";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Maşınlar yüklənmədi:\n" + ex.Message, "Xəta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            selectedId = 0;
            txtBrand.Clear();
            txtModel.Clear();
            txtPlate.Clear();
            txtPrice.Clear();
            chkAvailable.Checked = true;
            dgvCars.ClearSelection();
        }

        // Xanaları yoxlayır, qiyməti decimal-a çevirir
        private bool ReadInputs(out decimal price)
        {
            price = 0;
            if (txtBrand.Text.Trim() == "" || txtModel.Text.Trim() == "" || txtPlate.Text.Trim() == "")
            {
                MessageBox.Show("Marka, model və nömrə nişanı boş ola bilməz.");
                return false;
            }
            if (!decimal.TryParse(txtPrice.Text.Replace(',', '.'), NumberStyles.Any,
                    CultureInfo.InvariantCulture, out price) || price <= 0)
            {
                MessageBox.Show("Günlük qiyməti düzgün rəqəmlə yazın (məs: 50).");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            decimal price;
            if (!ReadInputs(out price)) return;

            try
            {
                Database.Execute(
                    "INSERT INTO Cars (Brand, Model, PlateNo, DailyPrice, IsAvailable) VALUES (@b, @m, @p, @pr, @a)",
                    new SqlParameter("@b", txtBrand.Text.Trim()),
                    new SqlParameter("@m", txtModel.Text.Trim()),
                    new SqlParameter("@p", txtPlate.Text.Trim()),
                    new SqlParameter("@pr", price),
                    new SqlParameter("@a", chkAvailable.Checked));
                LoadCars();
                ClearInputs();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Bu nömrə nişanı artıq mövcuddur.");
                else
                    MessageBox.Show("Xəta:\n" + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Əvvəlcə cədvəldən bir maşın seçin.");
                return;
            }
            decimal price;
            if (!ReadInputs(out price)) return;

            try
            {
                Database.Execute(
                    "UPDATE Cars SET Brand=@b, Model=@m, PlateNo=@p, DailyPrice=@pr, IsAvailable=@a WHERE CarId=@id",
                    new SqlParameter("@b", txtBrand.Text.Trim()),
                    new SqlParameter("@m", txtModel.Text.Trim()),
                    new SqlParameter("@p", txtPlate.Text.Trim()),
                    new SqlParameter("@pr", price),
                    new SqlParameter("@a", chkAvailable.Checked),
                    new SqlParameter("@id", selectedId));
                LoadCars();
                ClearInputs();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Bu nömrə nişanı başqa maşında var.");
                else
                    MessageBox.Show("Xəta:\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Əvvəlcə cədvəldən bir maşın seçin.");
                return;
            }
            if (MessageBox.Show("Bu maşın silinsin?", "Təsdiq",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                Database.Execute("DELETE FROM Cars WHERE CarId=@id", new SqlParameter("@id", selectedId));
                LoadCars();
                ClearInputs();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("Bu maşının kirayə tarixçəsi var, ona görə silinə bilməz.");
                else
                    MessageBox.Show("Xəta:\n" + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void dgvCars_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvCars.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(row.Cells["CarId"].Value);
            txtBrand.Text = row.Cells["Brand"].Value.ToString();
            txtModel.Text = row.Cells["Model"].Value.ToString();
            txtPlate.Text = row.Cells["PlateNo"].Value.ToString();
            txtPrice.Text = Convert.ToDecimal(row.Cells["DailyPrice"].Value).ToString(CultureInfo.InvariantCulture);
            chkAvailable.Checked = Convert.ToBoolean(row.Cells["IsAvailable"].Value);
        }
    }
}