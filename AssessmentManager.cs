/* Project: Assessment Tracker
 * Cameron Kew
 * 30118752
 * C#One 
 * AT2.3
 * File: AssessmentManager.cs
 * 
 * Description:
 * This file manages the current and completed assessment collections 
 * and handles loading and saving assessment records to a text file .
 */


using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

// Manages the assessment collections and their text file
public class AssessmentManager
{
    // Stores the name of the text file used to save assessment records
    private readonly string filePath = "assessments.txt";

    // Stores assessments that are currently being completed
    public List<Assessment> Assessments { get; private set; } = new List<Assessment>();

    // Stores assessments that have received a satisfactory grade
    public List<Assessment> CompletedAssessments { get; private set; } = new List<Assessment>();

    // Loads existing assessment records from the text file
    public void LoadAssessmentsFromFile()
    {
        // Clear both collections before loading records
        Assessments.Clear();
        CompletedAssessments.Clear();

        // Check whether the assessment text file exists
        if (!File.Exists(filePath))
        {
            return;
        }

        // Open text file in read mode
        using (StreamReader reader = new StreamReader(filePath))
        {
            string? line;

            // Read each line sequentially until the end of the file
            while ((line = reader.ReadLine()) != null)
            {
                // Skip empty lines
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                // Split each part of the assessment record
                string[] parts = line.Split('|');

                // Support both old records with 4 values and new records with 5
                if ((parts.Length == 4 || parts.Length == 5) &&
                    DateTime.TryParseExact(
                        parts[3],
                        "dd-MM-yyyy",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime dueDate))
                {
                    // Use NYM as the default grade for older records
                    string grade = parts.Length == 5 ? parts[4] : "NYM";

                    // Create an assessment using the file information
                    Assessment assessment = new Assessment
                    {
                        UnitName = parts[0],
                        AssessmentName = parts[1],
                        AssessmentType = parts[2],
                        DueDate = dueDate,
                        Grade = grade
                    };

                    // Place satisfactory assessments in the completed collection
                    if (grade == "S")
                    {
                        CompletedAssessments.Add(assessment);
                    }
                    else if (grade == "NYM" || grade == "NYS")
                    {
                        Assessments.Add(assessment);
                    }
                }
            }
        }
    }

    // Saves both current and completed assessment records to the text file
    public void SaveAssessmentsToFile()
    {
        // Open text file in write mode
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            // Save all current assessments
            foreach (Assessment assessment in Assessments)
            {
                WriteAssessment(writer, assessment);
            }

            // Save all completed assessments
            foreach (Assessment assessment in CompletedAssessments)
            {
                WriteAssessment(writer, assessment);
            }
        }
    }

    // Writes one assessment record to the text file
    private void WriteAssessment(StreamWriter writer, Assessment assessment)
    {
        writer.WriteLine(
            $"{assessment.UnitName}|{assessment.AssessmentName}|" +
            $"{assessment.AssessmentType}|{assessment.DueDate:dd-MM-yyyy}|" +
            $"{assessment.Grade}");
    }

    // Updates an assessment grade and moves satisfactory assessments
    // from the current collection to the completed collection
    public void UpdateAssessmentGrade(Assessment assessment, string grade)
    {
        // Check that the supplied grade is valid
        if (grade != "NYM" && grade != "NYS" && grade != "S")
        {
            throw new ArgumentException("Invalid assessment grade.");
        }

        // Check that the assessment exists in the current collection
        if (!Assessments.Contains(assessment))
        {
            return;
        }

        // Update the assessment grade
        assessment.Grade = grade;

        // Move satisfactory assessments into the completed collection
        if (grade == "S")
        {
            Assessments.Remove(assessment);
            CompletedAssessments.Add(assessment);
        }

        // Save the updated assessment information
        SaveAssessmentsToFile();
    }

    /// <summary>
    /// Searches for an assessment by checking each assessment individually.
    /// </summary>
    /// <param name="assessmentName">The name of the assessment being searched for.</param>
    /// <returns>The matching assessment, or null if it cannot be found.</returns>
    public Assessment? SequentialSearch(string assessmentName)
    {
        // Loop through each current assessment
        foreach (Assessment assessment in Assessments)
        {
            // Compare assessment names without considering uppercase or lowercase
            if (string.Equals(
                assessment.AssessmentName,
                assessmentName,
                StringComparison.OrdinalIgnoreCase))
            {
                return assessment;
            }
        }

        // Return null if no matching assessment was found
        return null;
    }
}
