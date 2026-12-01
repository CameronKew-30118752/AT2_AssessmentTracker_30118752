using System;
using System.Windows;
using System.Windows.Controls;

namespace _30118752_AT2._3_GUI_1
{
    public partial class AssessmentCalendarWindow : Window
    {
        // Stores the Month Currently Being Displayed
        private DateTime selectedMonth;

        private readonly AssessmentManager assessmentManager;

        public AssessmentCalendarWindow(AssessmentManager manager)
        {
            InitializeComponent();

            assessmentManager = manager;

            // Start Displaying Current Month
            selectedMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            UpdateMonthHeading();

        }

        // Updates the Month and Year Heading
        private void UpdateMonthHeading()
        {
            txtMonthYear.Text = selectedMonth.ToString("MMMM yyyy");

            // Refreshes Calendar Whenever Month Changes
            GenerateCalendar();
        }

        private void GenerateCalendar()
        {
            calendarGrid.Children.Clear();

            // Find First Day of Selected Month
            DateTime firstDay = selectedMonth;

            // Calculate How Many Empty Spaces are Needed Before First Day 
            int firstDayOffset = ((int)firstDay.DayOfWeek + 6) % 7;

            // Calculate How Many Days are in Selected Month
            int daysInMonth = DateTime.DaysInMonth(selectedMonth.Year, selectedMonth.Month);

            // Calculate the Number of Calendar Cells Required
            int totalCells = (int)Math.Ceiling((firstDayOffset + daysInMonth) / 7.0) * 7;

            // Find the Date that Should Appear in the First Calendar Cell
            DateTime calendarStart = firstDay.AddDays(-firstDayOffset);

            // Create Each Calendar Day
            for (int i = 0; i < totalCells; i++)
            {
                DateTime currentDate = calendarStart.AddDays(i);

                // Create a Container for Each Calendar Day
                Border dayBorder = new Border
                {
                    BorderBrush = System.Windows.Media.Brushes.LightGray,
                    BorderThickness = new Thickness(0.5),
                    Padding = new Thickness(5),
                    MinHeight = 65
                };

                // Create the Date Number
                TextBlock dateText = new TextBlock
                {
                    Text = currentDate.Day.ToString(),
                    FontSize = 14,
                    FontWeight = FontWeights.Bold
                };

                // Display Dates Outside the Selected Month in Grey
                if (currentDate.Month != selectedMonth.Month)
                {
                    dateText.Foreground = System.Windows.Media.Brushes.Gray;
                }

                // Add the Date Number to the Calendar Cell
                StackPanel dayContent = new StackPanel();
                dayContent.Children.Add(dateText);

                // Display Assessments Scheduled For This Date
                foreach (Assessment assessment in assessmentManager.Assessments)
                {
                    if (assessment.DueDate.Date == currentDate.Date)
                    {
                        TextBlock assessmentText = new TextBlock
                        {
                            Text = assessment.AssessmentName,
                            FontSize = 11,
                            FontWeight = FontWeights.Bold,
                            TextWrapping = TextWrapping.Wrap,
                            Margin = new Thickness(0, 5, 0, 0)
                        };

                        if (assessment.DueDate.Date < DateTime.Today &&
                            (assessment.Grade == "NYM" || assessment.Grade == "NYS"))
                        {
                            assessmentText.Foreground = System.Windows.Media.Brushes.Red;
                        }

                        dayContent.Children.Add(assessmentText);
                    }
                }

                dayBorder.Child = dayContent;

                // Add the Completed Calendar Cell to the Grid
                calendarGrid.Children.Add(dayBorder);
            }

        }

        // Moves to the Previous Month
        private void btnPreviousMonth_Click(object sender, RoutedEventArgs e)
        {
            selectedMonth = selectedMonth.AddMonths(-1);
            UpdateMonthHeading();
        }

        // Moves to the Next Month
        private void btnNextMonth_Click(object sender, RoutedEventArgs e)
        {
            selectedMonth = selectedMonth.AddMonths(1);
            UpdateMonthHeading();
        }
        // Returns to the Menu
        private void btnReturnToMenu_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}