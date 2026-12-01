/* Project: Assessment Tracker
 * Cameron Kew
 * 30118752
 * C#One 
 * AT2.3
 * File: MenuWindow.xaml.cs
 * 
 * Description:
 * This file contains the code for the main menu window.
 * It allows users to navigate to the View, Add, and 
 * Delete assessments screens.
 */

using _30118752_AT2._3_GUI_1;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace _30118752_AT2._3_GUI1
{
    /// <summary>
    /// Displays the main menu and opens the selected assessment screen
    /// </summary>
    public partial class MenuWindow : Window
    {
        // Stores the shared assessment manager
        private readonly AssessmentManager assessmentManager;

        public MenuWindow(AssessmentManager manager)
        {
            InitializeComponent();

            // Keep the manager passed from the login window
            assessmentManager = manager;

            // Automatically save assessments when menu closes 
            Closing += MenuWindow_Closing;
        }

        /// <summary>
        /// Opens the View Assessments Screen
        /// </summary>
        private void btnViewAssessments_Click(object sender, RoutedEventArgs e)
        {
            ViewAssessmentsWindow viewWindow = new ViewAssessmentsWindow(assessmentManager);
            viewWindow.ShowDialog();
        }

        /// <summary>
        /// Opens the Add Assessments Screen
        /// </summary>
        private void btnAddAssessment_Click(object sender, RoutedEventArgs e)
        {
            AddAssessmentWindow addWindow = new AddAssessmentWindow(assessmentManager);
            addWindow.ShowDialog();
        }

        /// <summary>
        /// Opens the Delete Assessments Screen
        /// </summary>
        private void btnDeleteAssessment_Click(Object sender, RoutedEventArgs e)
        {
            DeleteAssessmentWindow deleteWindow = new DeleteAssessmentWindow(assessmentManager);
            deleteWindow.ShowDialog();
        }

        private void MenuWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                assessmentManager.SaveAssessmentsToFile();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving assessments: {ex.Message}", "Save Error");
            }
        }

        private void btnSaveAssessments_Click(object sender, RoutedEventArgs e)
        {
            try
            {


                //Save current and completed assessments to file 
                assessmentManager.SaveAssessmentsToFile();

                MessageBox.Show("Assesssments saved successfully.", "Save Assessments");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error Saving Assessments: {ex.Message}", "Save Error");
            }

        }

        private void btnLoadAssessments_Click(Object sender, RoutedEventArgs e)
        {
            try
            {
                // Load current and completed assessments from file 
                assessmentManager.LoadAssessmentsFromFile();

                MessageBox.Show("Assessments loaded successfully", "Load Assessments");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error Loading Assessments: {ex.Message}", "Load Error");
            }
        }

        private void btnCalendar_Click(object sender, RoutedEventArgs e)
        {
            AssessmentCalendarWindow calendarWindow = new AssessmentCalendarWindow(assessmentManager);
            calendarWindow.ShowDialog();
        }
    }
}
