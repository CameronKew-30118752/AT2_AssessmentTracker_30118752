
/* Project: Assessment Tracker
 * Cameron Kew
 * 30118752
 * C#One
 * AT2.3
 * File: CompletedAssessmentsWindow.xaml.cs
 *
 * Description:
 * This file contains the code for the Completed Assessments window.
 * It displays assessments that have been marked as satisfactory.
 */

using System.Windows;

namespace _30118752_AT2._3_GUI1
{
    public partial class CompletedAssessmentsWindow : Window
    {
        // Stores shared assessment manager
        private readonly AssessmentManager assessmentManager;


        public CompletedAssessmentsWindow(AssessmentManager manager)
        {
            InitializeComponent();

            // Store shared assessment manager
            assessmentManager = manager;

            // Display completed assessments
            dgvCompletedAssessments.ItemsSource = assessmentManager.CompletedAssessments;
        }

        private void btnReturnToMenu_Click(object sender, RoutedEventArgs e)
        {
            this.Close();

        }
    }
}
