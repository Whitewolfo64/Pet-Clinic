namespace MAW.PetClinic.UI
{
    partial class frmPetClinic
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblServices = new Label();
            lblCharges = new Label();
            lblTotal = new Label();
            cbxEmergency = new CheckBox();
            cbxExam = new CheckBox();
            cbxGrooming = new CheckBox();
            cbxSpay = new CheckBox();
            cbxVac = new CheckBox();
            cbxHour = new CheckBox();
            cbxDay = new CheckBox();
            cbxWeek = new CheckBox();
            btnClear = new Button();
            btnExit = new Button();
            lblEmergency = new Label();
            lblExam = new Label();
            lblGrooming = new Label();
            lblSpay = new Label();
            lblVac = new Label();
            lblHour = new Label();
            lblDay = new Label();
            lblWeek = new Label();
            SuspendLayout();
            // 
            // lblServices
            // 
            lblServices.AutoSize = true;
            lblServices.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblServices.Location = new Point(28, 37);
            lblServices.Name = "lblServices";
            lblServices.Size = new Size(188, 30);
            lblServices.TabIndex = 0;
            lblServices.Text = "Available Services";
            // 
            // lblCharges
            // 
            lblCharges.AutoSize = true;
            lblCharges.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCharges.Location = new Point(91, 405);
            lblCharges.Name = "lblCharges";
            lblCharges.Size = new Size(145, 30);
            lblCharges.TabIndex = 9;
            lblCharges.Text = "Total Charges";
            // 
            // lblTotal
            // 
            lblTotal.BorderStyle = BorderStyle.FixedSingle;
            lblTotal.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(285, 405);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(148, 30);
            lblTotal.TabIndex = 10;
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cbxEmergency
            // 
            cbxEmergency.AutoSize = true;
            cbxEmergency.Location = new Point(55, 79);
            cbxEmergency.Name = "cbxEmergency";
            cbxEmergency.Size = new Size(85, 19);
            cbxEmergency.TabIndex = 11;
            cbxEmergency.Text = "Emergency";
            cbxEmergency.UseVisualStyleBackColor = true;
            cbxEmergency.CheckedChanged += cbxEmergency_CheckedChanged;
            // 
            // cbxExam
            // 
            cbxExam.AutoSize = true;
            cbxExam.Location = new Point(55, 118);
            cbxExam.Name = "cbxExam";
            cbxExam.Size = new Size(54, 19);
            cbxExam.TabIndex = 12;
            cbxExam.Text = "Exam";
            cbxExam.UseVisualStyleBackColor = true;
            cbxExam.CheckedChanged += cbxExam_CheckedChanged;
            // 
            // cbxGrooming
            // 
            cbxGrooming.AutoSize = true;
            cbxGrooming.Location = new Point(55, 157);
            cbxGrooming.Name = "cbxGrooming";
            cbxGrooming.Size = new Size(80, 19);
            cbxGrooming.TabIndex = 13;
            cbxGrooming.Text = "Grooming";
            cbxGrooming.UseVisualStyleBackColor = true;
            cbxGrooming.CheckedChanged += cbxGrooming_CheckedChanged;
            // 
            // cbxSpay
            // 
            cbxSpay.AutoSize = true;
            cbxSpay.Location = new Point(55, 196);
            cbxSpay.Name = "cbxSpay";
            cbxSpay.Size = new Size(98, 19);
            cbxSpay.TabIndex = 14;
            cbxSpay.Text = "Spay / Neuter";
            cbxSpay.UseVisualStyleBackColor = true;
            cbxSpay.CheckedChanged += cbxSpay_CheckedChanged;
            // 
            // cbxVac
            // 
            cbxVac.AutoSize = true;
            cbxVac.Location = new Point(55, 235);
            cbxVac.Name = "cbxVac";
            cbxVac.Size = new Size(87, 19);
            cbxVac.TabIndex = 15;
            cbxVac.Text = "Vaccination";
            cbxVac.UseVisualStyleBackColor = true;
            cbxVac.CheckedChanged += cbxVac_CheckedChanged;
            // 
            // cbxHour
            // 
            cbxHour.AutoSize = true;
            cbxHour.Location = new Point(55, 274);
            cbxHour.Name = "cbxHour";
            cbxHour.Size = new Size(129, 19);
            cbxHour.TabIndex = 16;
            cbxHour.Text = "One Hour Boarding";
            cbxHour.UseVisualStyleBackColor = true;
            cbxHour.CheckedChanged += cbxHour_CheckedChanged;
            // 
            // cbxDay
            // 
            cbxDay.AutoSize = true;
            cbxDay.Location = new Point(55, 313);
            cbxDay.Name = "cbxDay";
            cbxDay.Size = new Size(122, 19);
            cbxDay.TabIndex = 17;
            cbxDay.Text = "One Day Boarding";
            cbxDay.UseVisualStyleBackColor = true;
            cbxDay.CheckedChanged += cbxDay_CheckedChanged;
            // 
            // cbxWeek
            // 
            cbxWeek.AutoSize = true;
            cbxWeek.Location = new Point(55, 352);
            cbxWeek.Name = "cbxWeek";
            cbxWeek.Size = new Size(131, 19);
            cbxWeek.TabIndex = 18;
            cbxWeek.Text = "One Week Boarding";
            cbxWeek.UseVisualStyleBackColor = true;
            cbxWeek.CheckedChanged += cbxWeek_CheckedChanged;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(141, 499);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 19;
            btnClear.Text = "&Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(285, 499);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 20;
            btnExit.Text = "E&xit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblEmergency
            // 
            lblEmergency.Location = new Point(285, 85);
            lblEmergency.Name = "lblEmergency";
            lblEmergency.Size = new Size(78, 14);
            lblEmergency.TabIndex = 21;
            lblEmergency.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblExam
            // 
            lblExam.Location = new Point(285, 124);
            lblExam.Name = "lblExam";
            lblExam.Size = new Size(78, 14);
            lblExam.TabIndex = 22;
            lblExam.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblGrooming
            // 
            lblGrooming.Location = new Point(285, 163);
            lblGrooming.Name = "lblGrooming";
            lblGrooming.Size = new Size(78, 14);
            lblGrooming.TabIndex = 23;
            lblGrooming.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSpay
            // 
            lblSpay.Location = new Point(285, 205);
            lblSpay.Name = "lblSpay";
            lblSpay.Size = new Size(78, 14);
            lblSpay.TabIndex = 24;
            lblSpay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblVac
            // 
            lblVac.Location = new Point(285, 241);
            lblVac.Name = "lblVac";
            lblVac.Size = new Size(78, 14);
            lblVac.TabIndex = 25;
            lblVac.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblHour
            // 
            lblHour.Location = new Point(285, 280);
            lblHour.Name = "lblHour";
            lblHour.Size = new Size(78, 14);
            lblHour.TabIndex = 26;
            lblHour.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDay
            // 
            lblDay.Location = new Point(285, 319);
            lblDay.Name = "lblDay";
            lblDay.Size = new Size(78, 14);
            lblDay.TabIndex = 27;
            lblDay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblWeek
            // 
            lblWeek.Location = new Point(285, 357);
            lblWeek.Name = "lblWeek";
            lblWeek.Size = new Size(78, 14);
            lblWeek.TabIndex = 28;
            lblWeek.TextAlign = ContentAlignment.MiddleRight;
            // 
            // frmPetClinic
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(515, 559);
            Controls.Add(lblWeek);
            Controls.Add(lblDay);
            Controls.Add(lblHour);
            Controls.Add(lblVac);
            Controls.Add(lblSpay);
            Controls.Add(lblGrooming);
            Controls.Add(lblExam);
            Controls.Add(lblEmergency);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(cbxWeek);
            Controls.Add(cbxDay);
            Controls.Add(cbxHour);
            Controls.Add(cbxVac);
            Controls.Add(cbxSpay);
            Controls.Add(cbxGrooming);
            Controls.Add(cbxExam);
            Controls.Add(cbxEmergency);
            Controls.Add(lblTotal);
            Controls.Add(lblCharges);
            Controls.Add(lblServices);
            Name = "frmPetClinic";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lions, Tigers and Bears Pet Clinic";
            Load += frmPetClinic_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblServices;
        private Label lblCharges;
        private Label lblTotal;
        private CheckBox cbxEmergency;
        private CheckBox cbxExam;
        private CheckBox cbxGrooming;
        private CheckBox cbxSpay;
        private CheckBox cbxVac;
        private CheckBox cbxHour;
        private CheckBox cbxDay;
        private CheckBox cbxWeek;
        private Button btnClear;
        private Button btnExit;
        private Label lblEmergency;
        private Label lblExam;
        private Label lblGrooming;
        private Label lblSpay;
        private Label lblVac;
        private Label lblHour;
        private Label lblDay;
        private Label lblWeek;
    }
}
