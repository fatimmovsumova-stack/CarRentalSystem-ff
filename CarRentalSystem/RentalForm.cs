using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CarRentalSystem
{
    public partial class RentalForm : Form
    {
        public RentalForm()
        {
            InitializeComponent();
        }

        private void RentalForm_Load(object sender, EventArgs e)
        {
            dtpStart.Value = DateTime.Today;
            dtpEnd.Value = DateTime.Today.AddDays(1);
            LoadCombos();
            LoadRentals();
        }

        private void LoadCombos()
        {
            try
            {
                cmbCustomer.DataSource = Database.GetTable(
                    "SELECT CustomerId, FullName FROM Customers ORDER BY FullName");
                cmbCustomer.DisplayMember = "FullName";
                cmbCustomer.ValueMember = "CustomerId";

                cmbCar.DataSource = Database.GetTable(
                    "SELECT CarId, Brand + ' ' + Model + ' (' + PlateNo + ')' AS Display, DailyPrice " +
                    "FROM Cars WHERE IsAvailable = 1 ORDER BY Brand");
                cmbCar.DisplayMember = "Display";
                cmbCar.ValueMember = "CarId";

                CalcTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Məlumat yüklənmədi:\n" + ex.Message, "Xəta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRentals()
        {
            try
            {
                dgvRentals.DataSource = Database.GetTable(
                    @"SELECT r.RentalId, c.FullName, ca.Brand + ' ' + ca.Model AS Car,
                             r.StartDate, r.EndDate, r.TotalPrice,
                             CASE WHEN r.IsReturned = 1 THEN N'Qaytarılıb' ELSE N'Kirayədə' END AS Status
                      FROM Rentals r
                      JOIN Customers c ON c.CustomerId = r.CustomerId
                      JOIN Cars ca ON ca.CarId = r.CarId
                      ORDER BY r.RentalId DESC");
                dgvRentals.Columns["RentalId"].Visible = false;
                dgvRentals.Columns["FullName"].HeaderText = "Müştəri";
                dgvRentals.Columns["Car"].HeaderText = "Maşın";
                dgvRentals.Columns["StartDate"].HeaderText = "Başlama";
                dgvRentals.Columns["EndDate"].HeaderText = "Bitmə";
                dgvRentals.Columns["TotalPrice"].HeaderText = "Məbləğ";
                dgvRentals.Columns["Status"].HeaderText = "Status";
                dgvRentals.Columns["StartDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dgvRentals.Columns["EndDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kirayələr yüklənmədi:\n" + ex.Message, "Xəta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Gün sayı x günlük qiymət
        private decimal CalcTotal()
        {
            DataRowView drv = cmbCar.SelectedItem as DataRowView;
            int days = (dtpEnd.Value.Date - dtpStart.Value.Date).Days;

            if (drv == null || days < 1)
            {
                lblTotal.Text = "0.00 AZN";
                return 0;
            }

            decimal total = days * Convert.ToDecimal(drv["DailyPrice"]);
            lblTotal.Text = total.ToString("0.00") + " AZN";
            return total;
        }

        private void InputChanged(object sender, EventArgs e)
        {
            CalcTotal();
        }

        private void btnRent_Click(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedValue == null)
            {
                MessageBox.Show("Əvvəlcə Müştərilər bölməsindən müştəri əlavə edin.");
                return;
            }
            if (cmbCar.SelectedValue == null)
            {
                MessageBox.Show("Kirayə üçün boş maşın yoxdur.");
                return;
            }

            decimal total = CalcTotal();
            if (total <= 0)
            {
                MessageBox.Show("Bitmə tarixi başlama tarixindən sonra olmalıdır.");
                return;
            }

            try
            {
                string sql = @"SET XACT_ABORT ON;
                               BEGIN TRAN;
                               INSERT INTO Rentals (CustomerId, CarId, StartDate, EndDate, TotalPrice, IsReturned)
                               VALUES (@c, @car, @s, @e, @t, 0);
                               UPDATE Cars SET IsAvailable = 0 WHERE CarId = @car;
                               COMMIT;";

                Database.Execute(sql,
                    new SqlParameter("@c", Convert.ToInt32(cmbCustomer.SelectedValue)),
                    new SqlParameter("@car", Convert.ToInt32(cmbCar.SelectedValue)),
                    new SqlParameter("@s", dtpStart.Value.Date),
                    new SqlParameter("@e", dtpEnd.Value.Date),
                    new SqlParameter("@t", total));

                MessageBox.Show("Maşın kirayəyə verildi.", "Uğurlu",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCombos();
                LoadRentals();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta:\n" + ex.Message);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvRentals.CurrentRow == null)
            {
                MessageBox.Show("Cədvəldən qaytarılacaq kirayəni seçin.");
                return;
            }
            if (dgvRentals.CurrentRow.Cells["Status"].Value.ToString() == "Qaytarılıb")
            {
                MessageBox.Show("Bu maşın artıq qaytarılıb.");
                return;
            }

            int rentalId = Convert.ToInt32(dgvRentals.CurrentRow.Cells["RentalId"].Value);

            try
            {
                string sql = @"SET XACT_ABORT ON;
                               BEGIN TRAN;
                               UPDATE Cars SET IsAvailable = 1
                                   WHERE CarId = (SELECT CarId FROM Rentals WHERE RentalId = @id);
                               UPDATE Rentals SET IsReturned = 1 WHERE RentalId = @id;
                               COMMIT;";

                Database.Execute(sql, new SqlParameter("@id", rentalId));

                MessageBox.Show("Maşın qaytarıldı.", "Uğurlu",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCombos();
                LoadRentals();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta:\n" + ex.Message);
            }
        }
    }
}