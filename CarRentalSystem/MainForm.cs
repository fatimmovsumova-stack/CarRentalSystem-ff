using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CarRentalSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadStats();
        }

        private int GetCount(string sql)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        private void LoadStats()
        {
            try
            {
                lblCarsCount.Text = GetCount("SELECT COUNT(*) FROM Cars").ToString();
                lblAvailableCount.Text = GetCount("SELECT COUNT(*) FROM Cars WHERE IsAvailable = 1").ToString();
                lblCustomersCount.Text = GetCount("SELECT COUNT(*) FROM Customers").ToString();
                lblRentalsCount.Text = GetCount("SELECT COUNT(*) FROM Rentals WHERE IsReturned = 0").ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Statistika yüklənmədi:\n" + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenForm(Form f)
        {
            f.ShowDialog();
            LoadStats(); // Form bağlananda rəqəmlər yenilənsin
        }

        private void btnCars_Click(object sender, EventArgs e)
        {
            OpenForm(new CarsForm());
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            OpenForm(new CustomersForm());
        }

        private void btnRentals_Click(object sender, EventArgs e)
        {
            OpenForm(new RentalForm());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
