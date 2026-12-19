namespace CarRentalSystem
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelSide = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblLogoSub = new System.Windows.Forms.Label();
            this.btnCars = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnRentals = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.panelCard1 = new System.Windows.Forms.Panel();
            this.lblCard1Title = new System.Windows.Forms.Label();
            this.lblCarsCount = new System.Windows.Forms.Label();
            this.panelCard2 = new System.Windows.Forms.Panel();
            this.lblCard2Title = new System.Windows.Forms.Label();
            this.lblAvailableCount = new System.Windows.Forms.Label();
            this.panelCard3 = new System.Windows.Forms.Panel();
            this.lblCard3Title = new System.Windows.Forms.Label();
            this.lblCustomersCount = new System.Windows.Forms.Label();
            this.panelCard4 = new System.Windows.Forms.Panel();
            this.lblCard4Title = new System.Windows.Forms.Label();
            this.lblRentalsCount = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // panelSide
            this.panelSide.BackColor = System.Drawing.Color.FromArgb(18, 32, 56);
            this.panelSide.Controls.Add(this.lblLogoSub);
            this.panelSide.Controls.Add(this.lblLogo);
            this.panelSide.Controls.Add(this.btnCars);
            this.panelSide.Controls.Add(this.btnCustomers);
            this.panelSide.Controls.Add(this.btnRentals);
            this.panelSide.Controls.Add(this.btnLogout);
            this.panelSide.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSide.Name = "panelSide";
            this.panelSide.Size = new System.Drawing.Size(230, 600);

            // lblLogo
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(22, 30);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Text = "CAR RENTAL";

            // lblLogoSub
            this.lblLogoSub.AutoSize = true;
            this.lblLogoSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLogoSub.ForeColor = System.Drawing.Color.FromArgb(0, 200, 180);
            this.lblLogoSub.Location = new System.Drawing.Point(25, 70);
            this.lblLogoSub.Name = "lblLogoSub";
            this.lblLogoSub.Text = "İdarəetmə paneli";

            // btnCars
            this.btnCars.BackColor = System.Drawing.Color.FromArgb(28, 47, 78);
            this.btnCars.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCars.FlatAppearance.BorderSize = 0;
            this.btnCars.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCars.Font = new System.Drawing.Font("Segoe UI", 11.5F);
            this.btnCars.ForeColor = System.Drawing.Color.White;
            this.btnCars.Location = new System.Drawing.Point(0, 130);
            this.btnCars.Name = "btnCars";
            this.btnCars.Size = new System.Drawing.Size(230, 52);
            this.btnCars.Text = "   Maşınlar";
            this.btnCars.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCars.UseVisualStyleBackColor = false;
            this.btnCars.Click += new System.EventHandler(this.btnCars_Click);

            // btnCustomers
            this.btnCustomers.BackColor = System.Drawing.Color.FromArgb(28, 47, 78);
            this.btnCustomers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustomers.FlatAppearance.BorderSize = 0;
            this.btnCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomers.Font = new System.Drawing.Font("Segoe UI", 11.5F);
            this.btnCustomers.ForeColor = System.Drawing.Color.White;
            this.btnCustomers.Location = new System.Drawing.Point(0, 188);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Size = new System.Drawing.Size(230, 52);
            this.btnCustomers.Text = "   Müştərilər";
            this.btnCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustomers.UseVisualStyleBackColor = false;
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);

            // btnRentals
            this.btnRentals.BackColor = System.Drawing.Color.FromArgb(28, 47, 78);
            this.btnRentals.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRentals.FlatAppearance.BorderSize = 0;
            this.btnRentals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRentals.Font = new System.Drawing.Font("Segoe UI", 11.5F);
            this.btnRentals.ForeColor = System.Drawing.Color.White;
            this.btnRentals.Location = new System.Drawing.Point(0, 246);
            this.btnRentals.Name = "btnRentals";
            this.btnRentals.Size = new System.Drawing.Size(230, 52);
            this.btnRentals.Text = "   Kirayələr";
            this.btnRentals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRentals.UseVisualStyleBackColor = false;
            this.btnRentals.Click += new System.EventHandler(this.btnRentals_Click);

            // btnLogout
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(200, 55, 70);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(20, 520);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(190, 42);
            this.btnLogout.Text = "Çıxış";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // lblHeader
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(18, 32, 56);
            this.lblHeader.Location = new System.Drawing.Point(260, 40);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Text = "Xoş gəlmisiniz";

            // lblWelcome
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(100, 110, 130);
            this.lblWelcome.Location = new System.Drawing.Point(264, 90);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Text = "Sistemin ümumi vəziyyəti aşağıda göstərilib.";

            // panelCard1
            this.panelCard1.BackColor = System.Drawing.Color.FromArgb(0, 150, 136);
            this.panelCard1.Controls.Add(this.lblCard1Title);
            this.panelCard1.Controls.Add(this.lblCarsCount);
            this.panelCard1.Location = new System.Drawing.Point(260, 150);
            this.panelCard1.Name = "panelCard1";
            this.panelCard1.Size = new System.Drawing.Size(180, 120);

            this.lblCard1Title.AutoSize = true;
            this.lblCard1Title.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblCard1Title.ForeColor = System.Drawing.Color.White;
            this.lblCard1Title.Location = new System.Drawing.Point(14, 14);
            this.lblCard1Title.Name = "lblCard1Title";
            this.lblCard1Title.Text = "Cəmi maşın";

            this.lblCarsCount.AutoSize = true;
            this.lblCarsCount.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblCarsCount.ForeColor = System.Drawing.Color.White;
            this.lblCarsCount.Location = new System.Drawing.Point(12, 50);
            this.lblCarsCount.Name = "lblCarsCount";
            this.lblCarsCount.Text = "0";

            // panelCard2
            this.panelCard2.BackColor = System.Drawing.Color.FromArgb(33, 111, 219);
            this.panelCard2.Controls.Add(this.lblCard2Title);
            this.panelCard2.Controls.Add(this.lblAvailableCount);
            this.panelCard2.Location = new System.Drawing.Point(450, 150);
            this.panelCard2.Name = "panelCard2";
            this.panelCard2.Size = new System.Drawing.Size(180, 120);

            this.lblCard2Title.AutoSize = true;
            this.lblCard2Title.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblCard2Title.ForeColor = System.Drawing.Color.White;
            this.lblCard2Title.Location = new System.Drawing.Point(14, 14);
            this.lblCard2Title.Name = "lblCard2Title";
            this.lblCard2Title.Text = "Boş maşın";

            this.lblAvailableCount.AutoSize = true;
            this.lblAvailableCount.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblAvailableCount.ForeColor = System.Drawing.Color.White;
            this.lblAvailableCount.Location = new System.Drawing.Point(12, 50);
            this.lblAvailableCount.Name = "lblAvailableCount";
            this.lblAvailableCount.Text = "0";

            // panelCard3
            this.panelCard3.BackColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.panelCard3.Controls.Add(this.lblCard3Title);
            this.panelCard3.Controls.Add(this.lblCustomersCount);
            this.panelCard3.Location = new System.Drawing.Point(640, 150);
            this.panelCard3.Name = "panelCard3";
            this.panelCard3.Size = new System.Drawing.Size(180, 120);

            this.lblCard3Title.AutoSize = true;
            this.lblCard3Title.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblCard3Title.ForeColor = System.Drawing.Color.White;
            this.lblCard3Title.Location = new System.Drawing.Point(14, 14);
            this.lblCard3Title.Name = "lblCard3Title";
            this.lblCard3Title.Text = "Müştərilər";

            this.lblCustomersCount.AutoSize = true;
            this.lblCustomersCount.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblCustomersCount.ForeColor = System.Drawing.Color.White;
            this.lblCustomersCount.Location = new System.Drawing.Point(12, 50);
            this.lblCustomersCount.Name = "lblCustomersCount";
            this.lblCustomersCount.Text = "0";

            // panelCard4
            this.panelCard4.BackColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.panelCard4.Controls.Add(this.lblCard4Title);
            this.panelCard4.Controls.Add(this.lblRentalsCount);
            this.panelCard4.Location = new System.Drawing.Point(830, 150);
            this.panelCard4.Name = "panelCard4";
            this.panelCard4.Size = new System.Drawing.Size(180, 120);

            this.lblCard4Title.AutoSize = true;
            this.lblCard4Title.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblCard4Title.ForeColor = System.Drawing.Color.White;
            this.lblCard4Title.Location = new System.Drawing.Point(14, 14);
            this.lblCard4Title.Name = "lblCard4Title";
            this.lblCard4Title.Text = "Aktiv kirayələr";

            this.lblRentalsCount.AutoSize = true;
            this.lblRentalsCount.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblRentalsCount.ForeColor = System.Drawing.Color.White;
            this.lblRentalsCount.Location = new System.Drawing.Point(12, 50);
            this.lblRentalsCount.Name = "lblRentalsCount";
            this.lblRentalsCount.Text = "0";

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1060, 600);
            this.Controls.Add(this.panelCard4);
            this.Controls.Add(this.panelCard3);
            this.Controls.Add(this.panelCard2);
            this.Controls.Add(this.panelCard1);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.panelSide);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Car Rental - Əsas menyu";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelSide;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblLogoSub;
        private System.Windows.Forms.Button btnCars;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnRentals;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel panelCard1;
        private System.Windows.Forms.Label lblCard1Title;
        private System.Windows.Forms.Label lblCarsCount;
        private System.Windows.Forms.Panel panelCard2;
        private System.Windows.Forms.Label lblCard2Title;
        private System.Windows.Forms.Label lblAvailableCount;
        private System.Windows.Forms.Panel panelCard3;
        private System.Windows.Forms.Label lblCard3Title;
        private System.Windows.Forms.Label lblCustomersCount;
        private System.Windows.Forms.Panel panelCard4;
        private System.Windows.Forms.Label lblCard4Title;
        private System.Windows.Forms.Label lblRentalsCount;
    }
}