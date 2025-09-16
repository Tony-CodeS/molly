using System;
using System.Windows.Forms;

namespace MollysMopedRental
{
    public partial class frmQuote : Form
    {
        // --- Constants ---
        const double RATE_1PERSON = 25.00;
        const double RATE_2PERSON = 42.00;
        const double RATE_SPORT = 75.00;

        const double SATELLITE = 6.09;        // per rental
        const double INSURANCE_RATE = 0.17;   // 17%
        const double TAX_RATE = 0.06;         // Michigan sales tax
        const double MPP_FEE = 1.23;          // per hour

        public frmQuote()
        {
            InitializeComponent();
        }

        private void frmQuote_Load(object sender, EventArgs e)
        {
            lstMoped.SelectedIndex = 0; // Default to first moped
            ResetForm();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Validate input
            int hours;
            if (!int.TryParse(txtHours.Text, out hours) || hours <= 0)
            {
                MessageBox.Show("Please enter a valid number of hours.", "Input Error");
                return;
            }

            // Base rental
            double baseRate = 0;
            switch (lstMoped.SelectedIndex)
            {
                case 0: baseRate = RATE_1PERSON * hours; break;
                case 1: baseRate = RATE_2PERSON * hours; break;
                case 2: baseRate = RATE_SPORT * hours; break;
            }

            // Extras
            double satellite = chkSatellite.Checked ? SATELLITE : 0;
            double insurance = chkInsurance.Checked ? (baseRate + satellite) * INSURANCE_RATE : 0;

            // Totals
            double subtotal = baseRate + satellite + insurance;
            double tax = subtotal * TAX_RATE;
            double fees = hours * MPP_FEE;
            double total = subtotal + tax + fees;

            // Display results
            lblBase.Text = baseRate.ToString("C2");
            lblSatellite.Text = satellite.ToString("C2");
            lblInsurance.Text = insurance.ToString("C2");
            lblTax.Text = tax.ToString("C2");
            lblFees.Text = fees.ToString("C2");
            lblTotal.Text = total.ToString("C2");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtHours.Text = "0";
            lstMoped.SelectedIndex = 0;
            chkSatellite.Checked = false;
            chkInsurance.Checked = false;
            ResetForm();
        }

        private void ResetForm()
        {
            lblBase.Text = "$0.00";
            lblSatellite.Text = "$0.00";
            lblInsurance.Text = "$0.00";
            lblTax.Text = "$0.00";
            lblFees.Text = "$0.00";
            lblTotal.Text = "$0.00";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void chkInsurance_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
