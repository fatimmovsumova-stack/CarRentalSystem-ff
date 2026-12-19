using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CarRentalSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";

            if (txtUsername.Text.Trim() == "" || txtPassword.Text == "")
            {
                lblError.Text = "İstifadəçi adı və parolu daxil edin.";
                return;
            }

            try
            {
                using (SqlConnection conn = Database.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT COUNT(*) FROM Users WHERE Username = @u AND Password = @p";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                        int count = (int)cmd.ExecuteScalar();
                        if (count > 0)
                        {
                            MainForm main = new MainForm();
                            main.FormClosed += (s, args) => this.Close();
                            main.Show();
                            this.Hide();
                        }
                        else
                        {
                            lblError.Text = "İstifadəçi adı və ya parol yanlışdır.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database-ə qoşulmaq alınmadı:\n" + ex.Message,
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}