namespace lab20
{
    public partial class Form1 : Form
    {
        struct MyDate
        {
            public int Year;
            public int Month;
            public int Day;
        }

        static bool IsLeap(int year)
        {
            if (year % 100 != 0)
                return year % 4 == 0;
            else
                return year % 400 == 0;
        }

        static int DaysInMonth(int month, int year)
        {
            int[] days = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

            if (month == 2 && IsLeap(year))
                return 29;

            return days[month - 1];
        }

        static string GetDayOfWeek(MyDate date)
        {
            int totalDays = 0;

            for (int y = 1; y < date.Year; y++)
                totalDays += IsLeap(y) ? 366 : 365;

            for (int m = 1; m < date.Month; m++)
                totalDays += DaysInMonth(m, date.Year);

            totalDays += date.Day - 1;

            string[] daysOfWeek = { "Понеділок", "Вівторок", "Середа", "Четвер", "П'ятниця", "Субота", "Неділя" };

            return daysOfWeek[totalDays % 7];
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            try
            {
                MyDate d;

                d.Year = int.Parse(txtYear.Text);
                d.Month = int.Parse(txtMonth.Text);
                d.Day = int.Parse(txtDay.Text);

                if (d.Month < 1 || d.Month > 12)
                    throw new Exception("Невірний місяць");

                if (d.Day < 1 || d.Day > DaysInMonth(d.Month, d.Year))
                    throw new Exception("Невірний день");

                lblResult.Text = GetDayOfWeek(d);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
