namespace MollysMopedRental
{
    partial class frmQuote
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
         
            BackColor = ColorTranslator.FromHtml("#9370DB"); // Medium Purple

            lblTitle = new Label();
            lblHoursPrompt = new Label();
            txtHours = new TextBox();
            lblMopedPrompt = new Label();
            lstMoped = new ListBox();
            chkSatellite = new CheckBox();
            chkInsurance = new CheckBox();
            lblQuoteInfoRight = new Label();
            lblBasePrompt = new Label();
            lblBase = new Label();
            lblSatellitePrompt = new Label();
            lblSatellite = new Label();
            lblInsurancePrompt = new Label();
            lblInsurance = new Label();
            lblTaxPrompt = new Label();
            lblTax = new Label();
            lblFeesPrompt = new Label();
            lblFees = new Label();
            lblTotalPrompt = new Label();
            lblTotal = new Label();
            btnQuote = new Button();
            btnReset = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Indigo;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold | FontStyle.Italic);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1143, 83);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Molly’s Moped Rental";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHoursPrompt
            // 
            lblHoursPrompt.AutoSize = true;
            lblHoursPrompt.ForeColor = Color.White;
            lblHoursPrompt.Location = new Point(43, 117);
            lblHoursPrompt.Margin = new Padding(4, 0, 4, 0);
            lblHoursPrompt.Name = "lblHoursPrompt";
            lblHoursPrompt.Size = new Size(117, 25);
            lblHoursPrompt.TabIndex = 1;
            lblHoursPrompt.Text = "Rental Hours:";
            // 
            // txtHours
            // 
            txtHours.Location = new Point(43, 150);
            txtHours.Margin = new Padding(4, 5, 4, 5);
            txtHours.Name = "txtHours";
            txtHours.Size = new Size(170, 31);
            txtHours.TabIndex = 2;
            txtHours.Text = "0";
            // 
            // lblMopedPrompt
            // 
            lblMopedPrompt.AutoSize = true;
            lblMopedPrompt.ForeColor = Color.White;
            lblMopedPrompt.Location = new Point(43, 217);
            lblMopedPrompt.Margin = new Padding(4, 0, 4, 0);
            lblMopedPrompt.Name = "lblMopedPrompt";
            lblMopedPrompt.Size = new Size(112, 25);
            lblMopedPrompt.TabIndex = 3;
            lblMopedPrompt.Text = "Vehicle Type:";
            // 
            // lstMoped
            // 
            lstMoped.FormattingEnabled = true;
            lstMoped.ItemHeight = 25;
            lstMoped.Items.AddRange(new object[] { "1 Person", "2 Person", "Sport" });
            lstMoped.Location = new Point(43, 250);
            lstMoped.Margin = new Padding(4, 5, 4, 5);
            lstMoped.Name = "lstMoped";
            lstMoped.Size = new Size(170, 79);
            lstMoped.TabIndex = 4;
            // 
            // chkSatellite
            // 
            chkSatellite.AutoSize = true;
            chkSatellite.ForeColor = Color.White;
            chkSatellite.Location = new Point(43, 367);
            chkSatellite.Margin = new Padding(4, 5, 4, 5);
            chkSatellite.Name = "chkSatellite";
            chkSatellite.Size = new Size(150, 29);
            chkSatellite.TabIndex = 5;
            chkSatellite.Text = "Satellite Radio";
            chkSatellite.UseVisualStyleBackColor = true;
            // 
            // chkInsurance
            // 
            chkInsurance.AutoSize = true;
            chkInsurance.ForeColor = Color.White;
            chkInsurance.Location = new Point(43, 417);
            chkInsurance.Margin = new Padding(4, 5, 4, 5);
            chkInsurance.Name = "chkInsurance";
            chkInsurance.Size = new Size(156, 29);
            chkInsurance.TabIndex = 6;
            chkInsurance.Text = "Extra Insurance";
            chkInsurance.UseVisualStyleBackColor = true;
            // 
            // lblQuoteInfoRight
            // 
            lblQuoteInfoRight.AutoSize = true;
            lblQuoteInfoRight.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblQuoteInfoRight.ForeColor = Color.White;
            lblQuoteInfoRight.Location = new Point(571, 110); // shifted lower for spacing
            lblQuoteInfoRight.Margin = new Padding(18, 18, 18, 0);
            lblQuoteInfoRight.Name = "lblQuoteInfoRight";
            lblQuoteInfoRight.Size = new Size(189, 28);
            lblQuoteInfoRight.TabIndex = 7;
            lblQuoteInfoRight.Text = "Quote Information";
            // 
            // lblBasePrompt
            // 
            lblBasePrompt.AutoSize = true;
            lblBasePrompt.ForeColor = Color.White;
            lblBasePrompt.Location = new Point(571, 160);
            lblBasePrompt.Margin = new Padding(4, 0, 4, 0);
            lblBasePrompt.Name = "lblBasePrompt";
            lblBasePrompt.Size = new Size(105, 25);
            lblBasePrompt.TabIndex = 8;
            lblBasePrompt.Text = "Base Rental:";
            // 
            // lblBase
            // 
            lblBase.ForeColor = Color.White;
            lblBase.Location = new Point(743, 160);
            lblBase.Margin = new Padding(4, 0, 4, 0);
            lblBase.Name = "lblBase";
            lblBase.Size = new Size(171, 38);
            lblBase.TabIndex = 9;
            lblBase.Text = "$0.00";
            lblBase.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSatellitePrompt
            // 
            lblSatellitePrompt.AutoSize = true;
            lblSatellitePrompt.ForeColor = Color.White;
            lblSatellitePrompt.Location = new Point(571, 215);
            lblSatellitePrompt.Margin = new Padding(4, 0, 4, 0);
            lblSatellitePrompt.Name = "lblSatellitePrompt";
            lblSatellitePrompt.Size = new Size(128, 25);
            lblSatellitePrompt.TabIndex = 10;
            lblSatellitePrompt.Text = "Satellite Radio:";
            // 
            // lblSatellite
            // 
            lblSatellite.ForeColor = Color.White;
            lblSatellite.Location = new Point(743, 215);
            lblSatellite.Margin = new Padding(4, 0, 4, 0);
            lblSatellite.Name = "lblSatellite";
            lblSatellite.Size = new Size(171, 38);
            lblSatellite.TabIndex = 11;
            lblSatellite.Text = "$0.00";
            lblSatellite.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblInsurancePrompt
            // 
            lblInsurancePrompt.AutoSize = true;
            lblInsurancePrompt.ForeColor = Color.White;
            lblInsurancePrompt.Location = new Point(571, 270);
            lblInsurancePrompt.Margin = new Padding(4, 0, 4, 0);
            lblInsurancePrompt.Name = "lblInsurancePrompt";
            lblInsurancePrompt.Size = new Size(134, 25);
            lblInsurancePrompt.TabIndex = 12;
            lblInsurancePrompt.Text = "Extra Insurance:";
            // 
            // lblInsurance
            // 
            lblInsurance.ForeColor = Color.White;
            lblInsurance.Location = new Point(743, 270);
            lblInsurance.Margin = new Padding(4, 0, 4, 0);
            lblInsurance.Name = "lblInsurance";
            lblInsurance.Size = new Size(171, 38);
            lblInsurance.TabIndex = 13;
            lblInsurance.Text = "$0.00";
            lblInsurance.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTaxPrompt
            // 
            lblTaxPrompt.AutoSize = true;
            lblTaxPrompt.ForeColor = Color.White;
            lblTaxPrompt.Location = new Point(571, 330);
            lblTaxPrompt.Margin = new Padding(4, 0, 4, 0);
            lblTaxPrompt.Name = "lblTaxPrompt";
            lblTaxPrompt.Size = new Size(40, 25);
            lblTaxPrompt.TabIndex = 14;
            lblTaxPrompt.Text = "Tax:";
            // 
            // lblTax
            // 
            lblTax.ForeColor = Color.White;
            lblTax.Location = new Point(743, 330);
            lblTax.Margin = new Padding(4, 0, 4, 0);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(171, 38);
            lblTax.TabIndex = 15;
            lblTax.Text = "$0.00";
            lblTax.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblFeesPrompt
            // 
            lblFeesPrompt.AutoSize = true;
            lblFeesPrompt.ForeColor = Color.White;
            lblFeesPrompt.Location = new Point(571, 385);
            lblFeesPrompt.Margin = new Padding(4, 0, 4, 0);
            lblFeesPrompt.Name = "lblFeesPrompt";
            lblFeesPrompt.Size = new Size(51, 25);
            lblFeesPrompt.TabIndex = 16;
            lblFeesPrompt.Text = "Fees:";
            // 
            // lblFees
            // 
            lblFees.ForeColor = Color.White;
            lblFees.Location = new Point(743, 385);
            lblFees.Margin = new Padding(4, 0, 4, 0);
            lblFees.Name = "lblFees";
            lblFees.Size = new Size(171, 38);
            lblFees.TabIndex = 17;
            lblFees.Text = "$0.00";
            lblFees.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalPrompt
            // 
            lblTotalPrompt.AutoSize = true;
            lblTotalPrompt.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalPrompt.ForeColor = Color.White;
            lblTotalPrompt.Location = new Point(571, 440);
            lblTotalPrompt.Margin = new Padding(4, 0, 4, 0);
            lblTotalPrompt.Name = "lblTotalPrompt";
            lblTotalPrompt.Size = new Size(70, 28);
            lblTotalPrompt.TabIndex = 18;
            lblTotalPrompt.Text = " Total:";
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.ForeColor = Color.White;
            lblTotal.Location = new Point(743, 440);
            lblTotal.Margin = new Padding(4, 0, 4, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(171, 38);
            lblTotal.TabIndex = 19;
            lblTotal.Text = "$0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnQuote
            // 
            btnQuote.BackColor = Color.Indigo;
            btnQuote.ForeColor = Color.White;
            btnQuote.Location = new Point(171, 550);
            btnQuote.Margin = new Padding(4, 5, 4, 5);
            btnQuote.Name = "btnQuote";
            btnQuote.Size = new Size(171, 67);
            btnQuote.TabIndex = 20;
            btnQuote.Text = "Get Quote";
            btnQuote.UseVisualStyleBackColor = false;
            btnQuote.Click += btnCalculate_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.Indigo;
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(371, 550);
            btnReset.Margin = new Padding(4, 5, 4, 5);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(171, 67);
            btnReset.TabIndex = 21;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Indigo;
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(571, 550);
            btnExit.Margin = new Padding(4, 5, 4, 5);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(171, 67);
            btnExit.TabIndex = 22;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // frmQuote
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 667);
            Controls.Add(btnExit);
            Controls.Add(btnReset);
            Controls.Add(btnQuote);
            Controls.Add(lblTotal);
            Controls.Add(lblTotalPrompt);
            Controls.Add(lblFees);
            Controls.Add(lblFeesPrompt);
            Controls.Add(lblTax);
            Controls.Add(lblTaxPrompt);
            Controls.Add(lblInsurance);
            Controls.Add(lblInsurancePrompt);
            Controls.Add(lblSatellite);
            Controls.Add(lblSatellitePrompt);
            Controls.Add(lblBase);
            Controls.Add(lblBasePrompt);
            Controls.Add(lblQuoteInfoRight);
            Controls.Add(chkInsurance);
            Controls.Add(chkSatellite);
            Controls.Add(lstMoped);
            Controls.Add(lblMopedPrompt);
            Controls.Add(txtHours);
            Controls.Add(lblHoursPrompt);
            Controls.Add(lblTitle);
            Margin = new Padding(4, 5, 4, 5);
            Name = "frmQuote";
            Text = "Molly’s Moped Rental – Quote";
            Load += frmQuote_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHoursPrompt;
        private System.Windows.Forms.TextBox txtHours;
        private System.Windows.Forms.Label lblMopedPrompt;
        private System.Windows.Forms.ListBox lstMoped;
        private System.Windows.Forms.CheckBox chkSatellite;
        private System.Windows.Forms.CheckBox chkInsurance;
        private System.Windows.Forms.Label lblQuoteInfoRight;
        private System.Windows.Forms.Label lblBasePrompt;
        private System.Windows.Forms.Label lblBase;
        private System.Windows.Forms.Label lblSatellitePrompt;
        private System.Windows.Forms.Label lblSatellite;
        private System.Windows.Forms.Label lblInsurancePrompt;
        private System.Windows.Forms.Label lblInsurance;
        private System.Windows.Forms.Label lblTaxPrompt;
        private System.Windows.Forms.Label lblTax;
        private System.Windows.Forms.Label lblFeesPrompt;
        private System.Windows.Forms.Label lblFees;
        private System.Windows.Forms.Label lblTotalPrompt;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnQuote;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnExit;
    }
}
