namespace Start
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSportsmen_Click(object sender, EventArgs e)
        {
            SportsmenForm form = new SportsmenForm();
            form.ShowDialog();
        }

        private void btnCoaches_Click(object sender, EventArgs e)
        {
            var form = new CoachesForm();
            form.ShowDialog();
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            var form = new AttendanceForm();
            form.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            var form = new ReportsForm();
            form.ShowDialog();
        }
    }
}
