using System;

namespace MAW.PetClinic.UI
{
    public partial class frmPetClinic : Form
    {
        // Declare variables
        const double EMER = 125,
              EXAM = 50,
              GROOMING = 25,
              SPAY = 250,
              VAC = 100,
              HOUR = 50,
              DAY = 250,
              WEEK = 500;

        double dblRTotal,
               dblEmer,
               dblExam,
               dblGrooming,
               dblSpay,
               dblVac,
               dblHour,
               dblDay,
               dblWeek;


        public frmPetClinic()
        {
            InitializeComponent();
        }

        // Start form with total at 0

        private void frmPetClinic_Load(object sender, EventArgs e)
        {
            lblTotal.Text = dblRTotal.ToString("C");
            dblRTotal = dblEmer + dblExam + dblGrooming + dblSpay + dblVac + dblHour + dblDay + dblWeek;
        }

        // Checkbox functions

        private void cbxEmergency_CheckedChanged(object sender, EventArgs e)
        {
            if (cbxEmergency.Checked == true)
            {
                lblEmergency.Text = EMER.ToString("C");
                dblEmer = EMER;
                dblRTotal = dblEmer+dblExam+dblGrooming+dblSpay+dblVac+dblHour+dblDay+dblWeek;
                lblTotal.Text = dblRTotal.ToString("C");
            }
            else if (cbxEmergency.Checked == false)
            {
                lblEmergency.Text = String.Empty;
                dblEmer = 0;
                dblRTotal = dblEmer + dblExam + dblGrooming + dblSpay + dblVac + dblHour + dblDay + dblWeek;
                lblTotal.Text = dblRTotal.ToString("C");
            }
            
        }
        private void cbxExam_CheckedChanged(object sender, EventArgs e)
        {
            if (cbxExam.Checked == true)
            {
                lblExam.Text = EXAM.ToString("C");
                dblExam = EXAM;
                dblRTotal = dblEmer + dblExam + dblGrooming + dblSpay + dblVac + dblHour + dblDay + dblWeek;
                lblTotal.Text = dblRTotal.ToString("C");
            }
            else if (cbxExam.Checked == false)
            {
                lblExam.Text = String.Empty;
                dblExam = 0;
                dblRTotal = dblEmer + dblExam + dblGrooming + dblSpay + dblVac + dblHour + dblDay + dblWeek;
                lblTotal.Text = dblRTotal.ToString("C");
            }
        }
        private void cbxGrooming_CheckedChanged(object sender, EventArgs e)
        {
            if (cbxGrooming.Checked == true)
            {
                lblGrooming.Text = GROOMING.ToString("C");
                dblGrooming = GROOMING;
                dblRTotal = dblEmer + dblExam + dblGrooming + dblSpay + dblVac + dblHour + dblDay + dblWeek;
                lblTotal.Text = dblRTotal.ToString("C");
            }
            else if (cbxGrooming.Checked == false)
            {
                lblGrooming.Text = String.Empty;
                dblGrooming = 0;
                dblRTotal = dblEmer + dblExam + dblGrooming + dblSpay + dblVac + dblHour + dblDay + dblWeek;
                lblTotal.Text = dblRTotal.ToString("C");
            }
        }
        private void cbxSpay_CheckedChanged(object sender, EventArgs e)
        {
            if (cbxSpay.Checked == true)
            {
                lblSpay.Text = SPAY.ToString("C");
                dblSpay = SPAY;
                dblRTotal = dblEmer + dblExam + dblGrooming + dblSpay + dblVac + dblHour + dblDay + dblWeek;
                lblTotal.Text = dblRTotal.ToString("C");
            }
            else if (cbxSpay.Checked == false)
            {
                lblSpay.Text = String.Empty;
                dblSpay = 0;
                dblRTotal = dblEmer + dblExam + dblGrooming + dblSpay + dblVac + dblHour + dblDay + dblWeek;
                lblTotal.Text = dblRTotal.ToString("C");
            }
        }
        private void cbxVac_CheckedChanged(object sender, EventArgs e)
        {
            if (cbxVac.Checked == true)
            {
                lblVac.Text = VAC.ToString("C");
                dblVac = VAC;
                dblRTotal = dblEmer + dblExam + dblGrooming + dblSpay + dblVac + dblHour + dblDay + dblWeek;
                lblTotal.Text = dblRTotal.ToString("C");
            }
            else if (cbxVac.Checked == false)
            {
                lblVac.Text = String.Empty;
                dblVac = 0;
                dblRTotal = dblEmer + dblExam + dblGrooming + dblSpay + dblVac + dblHour + dblDay + dblWeek;
                lblTotal.Text = dblRTotal.ToString("C");
            }
        }
        private void cbxHour_CheckedChanged(object sender, EventArgs e)
        {
            if (cbxHour.Checked == true)
            {
                lblHour.Text = HOUR.ToString("C");
                dblHour = HOUR;
                dblRTotal = dblEmer + dblExam + dblGrooming + dblSpay + dblVac + dblHour + dblDay + dblWeek;
                lblTotal.Text = dblRTotal.ToString("C");
            }
            else if (cbxHour.Checked == false)
            {
                lblHour.Text = String.Empty;
                dblHour = 0;
                dblRTotal = dblEmer + dblExam + dblGrooming + dblSpay + dblVac + dblHour + dblDay + dblWeek;
                lblTotal.Text = dblRTotal.ToString("C");
            }
        }
        private void cbxDay_CheckedChanged(object sender, EventArgs e)
        {
            if (cbxDay.Checked == true)
            {
                lblDay.Text = DAY.ToString("C");
                dblDay = DAY;
                dblRTotal = dblEmer + dblExam + dblGrooming + dblSpay + dblVac + dblHour + dblDay + dblWeek;
                lblTotal.Text = dblRTotal.ToString("C");
            }
            else if (cbxDay.Checked == false)
            {
                lblDay.Text = String.Empty;
                dblDay = 0;
                dblRTotal = dblEmer + dblExam + dblGrooming + dblSpay + dblVac + dblHour + dblDay + dblWeek;
                lblTotal.Text = dblRTotal.ToString("C");
            }
        }
        private void cbxWeek_CheckedChanged(object sender, EventArgs e)
        {
            if (cbxWeek.Checked == true)
            {
                lblWeek.Text = WEEK.ToString("C");
                dblWeek = WEEK;
                dblRTotal = dblEmer + dblExam + dblGrooming + dblSpay + dblVac + dblHour + dblDay + dblWeek;
                lblTotal.Text = dblRTotal.ToString("C");
            }
            else if (cbxWeek.Checked == false)
            {
                lblWeek.Text = String.Empty;
                dblWeek = 0;
                dblRTotal = dblEmer + dblExam + dblGrooming + dblSpay + dblVac + dblHour + dblDay + dblWeek;
                lblTotal.Text = dblRTotal.ToString("C");
            }
        }

        // Clear all checkboxes and labels

        private void btnClear_Click(object sender, EventArgs e)
        {
            cbxEmergency.Checked = false;
            cbxExam.Checked = false;
            cbxGrooming.Checked = false;
            cbxSpay.Checked = false;
            cbxVac.Checked = false;
            cbxHour.Checked = false;
            cbxDay.Checked = false;
            cbxWeek.Checked = false;
            dblRTotal = 0;
            lblTotal.Text = dblRTotal.ToString("C");
        }

        // Exit the program

        private void btnExit_Click(object sender, EventArgs e)
        { 
            Application.Exit();
        }

    }
}
