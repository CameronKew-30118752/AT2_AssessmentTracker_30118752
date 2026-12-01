/* Project: Assessment Tracker
 * Cameron Kew
 * 30118752
 * C#One 
 * AT2.3
 * File: ViewAssessmentsWindow.xaml.cs
 * 
 * Description:
 * This file contains the code for the View Assessments window.
 * It displays and filters assessments using the shared AssessmentManager.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace _30118752_AT2._3_GUI1
{
    /// <summary>
    /// Displays and filters all current assessments.
    /// </summary>
    public partial class ViewAssessmentsWindow : Window
    {
        // Stores the assessment manager shared by the other windows
        private readonly AssessmentManager assessmentManager;

        /// <summary>
        /// Initialises the window and loads the assessments into the table.
        /// </summary>
        /// <param name="manager">The shared assessment manager.</param>
        public ViewAssessmentsWindow(AssessmentManager manager)
        {
            InitializeComponent();

            // Keep a reference to the shared assessment manager
            assessmentManager = manager;

            // Load Both Assessment Tables
            RefreshAssessmentGrids();
        }

        /// <summary>
        /// Refreshes Both Assessment Tables
        /// </summary>
        private void RefreshAssessmentGrids()
        {
            // Combine Current and Completed Assessments
            List<Assessment> allAssessments = assessmentManager.Assessments.Concat(assessmentManager.CompletedAssessments).ToList();

            // Display All Assessments, Including Completed Assessments
            dgvAssessments.ItemsSource = null;
            dgvAssessments.ItemsSource = allAssessments;

            // Display Only Current Assessments (NYM and NYS)
            dgvCurrentAssessments.ItemsSource = null;
            dgvCurrentAssessments.ItemsSource = assessmentManager.Assessments.ToList();
        }

        /// <summary>
        /// Filters assessments using the selected category and search value.
        /// </summary>
        private void btnSearchAssessment_Click(object sender, RoutedEventArgs e)
        {
            // Get the value entered by the user
            string searchValue = txtSearchAssessment.Text.Trim();

            // Check that the search box is not empty
            if (String.IsNullOrWhiteSpace(searchValue))
            {
                MessageBox.Show("Please enter a value to filter by.");
                return;
            }

            // Get the selected filtering category
            string filterCategory =
                (cboFilterBy.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

            // Get All Assessments for Filtering
            List<Assessment> allAssessments = assessmentManager.Assessments.Concat(assessmentManager.CompletedAssessments).ToList();

            // Create a list containing matching assessments
            List<Assessment> filteredAssessments;
            List<Assessment> filteredCurrentAssessments;

            // Check which category the user selected
            switch (filterCategory)
            {
                case "Unit":
                    filteredAssessments = allAssessments
                        .Where(a => a.UnitName.Contains(
                            searchValue, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                    break;

                case "Assessment Type":
                    filteredAssessments = allAssessments
                        .Where(a => a.AssessmentType.Contains(
                            searchValue, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                    break;

                case "Assessment Name":
                    filteredAssessments = allAssessments
                        .Where(a => a.AssessmentName.Contains(
                            searchValue, StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    break;

                default:
                    MessageBox.Show("Please select a valid filter category.");
                    return;
            }

            // Filter Matching Results to Show Only Current Assessments
            filteredCurrentAssessments = filteredAssessments.Where(a => a.Grade == "NYM" || a.Grade == "NYS").ToList();

            // Display the matching assessments
            dgvAssessments.ItemsSource = filteredAssessments;
            dgvCurrentAssessments.ItemsSource = filteredCurrentAssessments;

            // Display a message if no matching assessments were found
            if (filteredAssessments.Count == 0)
            {
                MessageBox.Show("No matching assessments were found.");
            }
        }

        /// <summary>
        /// Restores the DataGrid to display all current assessments.
        /// </summary>
        private void btnShowAllAssessments_Click(object sender, RoutedEventArgs e)
        {
            // Clear the search box
            txtSearchAssessment.Clear();

            // Restore the full assessment collection
            dgvAssessments.ItemsSource = null;
            dgvAssessments.ItemsSource = assessmentManager.Assessments;
        }

        /// <summary>
        /// Gets the Assessment Selected in the Active Tab
        /// </summary>
        private Assessment? GetSelectedAssessment()
        {
            // Check Which Tab is Currently Selected
            if (tabAssessmentViews.SelectedIndex == 0)
            {
                return dgvAssessments.SelectedItem as Assessment;
            }
            else
            {
                return dgvCurrentAssessments.SelectedItem as Assessment;
            }
        }
        /// <summary>
        /// Updates the grade of the selected assessment
        /// </summary>
        private void btnUpdateGrade_Click(object sender, RoutedEventArgs e)
        {
            // Get the selected assessment from the active tab
            Assessment? selectedAssessment = GetSelectedAssessment();

            // Check whether an assessment has been selected
            if (selectedAssessment == null)
            {
                MessageBox.Show("Please select an assessment to update.");
                return;
            }

            // Only current assessments can have their grade updated here
            if (!assessmentManager.Assessments.Contains(selectedAssessment))
            {
                MessageBox.Show(
                    "This assessment has already been completed.",
                    "Completed Assessment",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            // Get the grade selected by the user
            string selectedGrade =
                (cboAssessmentGrade.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

            // Update the assessment grade using AssessmentManager
            assessmentManager.UpdateAssessmentGrade(selectedAssessment, selectedGrade);

            // Refresh both assessment tables
            RefreshAssessmentGrids();

            // Display a confirmation message
            if (selectedGrade == "S")
            {
                MessageBox.Show(
                    "Assessment marked satisfactory and moved to completed assessments.");
            }
            else
            {
                MessageBox.Show("Assessment grade updated successfully.");
            }
        }

        /// <summary>
        /// Opens the Edit Assessment window for the selected assessment
        /// </summary>
        private void btnEditAssessment_Click(object sender, RoutedEventArgs e)
        {
            // Get the selected assessment from the active tab
            Assessment? selectedAssessment = GetSelectedAssessment();

            // Check whether an assessment has been selected
            if (selectedAssessment == null)
            {
                MessageBox.Show(
                    "Please select an assessment to edit.",
                    "No Assessment Selected",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Open the edit assessment window and pass the selected assessment
            EditAssessmentWindow editWindow =
                new EditAssessmentWindow(assessmentManager, selectedAssessment);

            editWindow.ShowDialog();

            // Refresh both assessment tables after editing
            RefreshAssessmentGrids();
        }

        private void btnViewCompleted_Click(object sender, RoutedEventArgs e)
        {
            // Open completed assessments window 
            CompletedAssessmentsWindow completedWindow = new CompletedAssessmentsWindow(assessmentManager);

            completedWindow.ShowDialog();
        }
        /// <summary>
        /// Closes this window and returns to the main menu.
        /// </summary>
        private void btnReturnToMenu_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}

