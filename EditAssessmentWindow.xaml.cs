
/* Project: Assessment Tracker
 * Cameron Kew
 * 30118752
 * C#One
 * AT2.3
 * File: EditAssessmentWindow.xaml.cs
 *
 * Description:
 * This file contains the code for the Edit Assessment window.
 * It loads an existing assessment, allows the user to modify its
 * details and saves the changes using AssessmentManager.
 */

using System;
using System.Windows;
using System.Windows.Controls;

namespace _30118752_AT2._3_GUI1
{
    /// <summary>
    /// Allows users to edit an existing assessment
    /// </summary>
    public partial class EditAssessmentWindow : Window
    {
        // Stores the shared assessment manager
        private readonly AssessmentManager assessmentManager;

        //  Stores the assessment being edited
        private readonly Assessment selectedAssessment;

        /// <summary>
        /// Initialises the window with the selected assessment
        /// </summary>
        /// <param name="manager">The shared assessment manager</param>
        /// <param name="assessment">The assessment being edited</param>
        public EditAssessmentWindow(AssessmentManager manager, Assessment assessment)
        {
            InitializeComponent();

            // Store the manager and selected assessment
            assessmentManager = manager;
            selectedAssessment = assessment;

            // Load the existing assessment details into the fields
            txtUnitName.Text = selectedAssessment.UnitName;
            txtAssessmentName.Text = selectedAssessment.AssessmentName;
            dpDueDate.SelectedDate = selectedAssessment.DueDate;

            // Select the existing assessment type in the dropdown
            foreach (ComboBoxItem item in cmbAssessmentType.Items)
            {
                if (item.Content?.ToString() == selectedAssessment.AssessmentType)
                {
                    cmbAssessmentType.SelectedItem = item;
                    break;
                }
            }
        }

        /// <summary>
        /// Validates and saves the updated assessment details
        /// </summary>
        private void btnSaveChanges_Click(object sender, RoutedEventArgs e)
        {
            // Check that all required fields have been completed
            if (string.IsNullOrWhiteSpace(txtUnitName.Text) ||
                string.IsNullOrWhiteSpace(txtAssessmentName.Text) ||
                cmbAssessmentType.SelectedItem == null ||
                dpDueDate.SelectedDate == null)
            {
                MessageBox.Show(
                    "Please complete all fields before saving changes.",
                    "Missing Information",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Get the selected assessment type from the dropdown
            ComboBoxItem selectedType =
                (ComboBoxItem)cmbAssessmentType.SelectedItem;

            // Update the existing assessment details
            selectedAssessment.UnitName = txtUnitName.Text.Trim();
            selectedAssessment.AssessmentName = txtAssessmentName.Text.Trim();
            selectedAssessment.AssessmentType = selectedType.Content?.ToString() ?? "";
            selectedAssessment.DueDate = dpDueDate.SelectedDate.Value;

            // Save the updated assessment information to the text file
            assessmentManager.SaveAssessmentsToFile();

            // Confirm that the changes were saved
            MessageBox.Show(
                "Assessment updated successfully.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            // Close the edit window
            this.Close();
        }

        /// <summary>
        /// Closes the window without saving changes
        /// </summary>
        private void btnReturnToMenu_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
