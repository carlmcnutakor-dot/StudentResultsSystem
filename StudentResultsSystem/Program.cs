using System;
using static System.Console;

namespace StudentResultsProcessingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            int totalStudents = 3;

            string[] studentNames = new string[totalStudents];
            string[] studentIDs = new string[totalStudents];
            string[] studentProgrammes = new string[totalStudents];
            string[] studentLevels = new string[totalStudents];

            double[,] studentScores = new double[totalStudents, 5];

            double[] totalScores = new double[totalStudents];
            double[] averageScores = new double[totalStudents];
            char[] grades = new char[totalStudents];
            string[] academicStatuses = new string[totalStudents];

            string[] courses = new string[]
            {
                "Programming with C#",
                "Database Systems",
                "Computer Networks",
                "Web Development",
                "Mathematics for Computing"
            };

            bool dataHasBeenEntered = false;
            bool keepRunning = true;
            string userChoice, rawInput;
            double currentStudentTotal, scoreInput;
            double currentAverage;

            //MAIN PROGRAM LOOP
            while (keepRunning)
            {
                WriteLine("===== STUDENT RESULTS PROCESSING SYSTEM =====");
                WriteLine("1. Enter Student Results");
                WriteLine("2. View Student Report");
                WriteLine("3. Exit");
                Write("Choose an option: ");

                userChoice = ReadLine();
                WriteLine();

                if (userChoice == "1")
                {
                    for (int i = 0; i < totalStudents; i++)
                    {
                        WriteLine("Enter details for Student " + (i + 1));

                        Write("Enter full name: ");
                        studentNames[i] = ReadLine();

                        Write("Enter student ID: ");
                        studentIDs[i] = ReadLine();

                        Write("Enter programme: ");
                        studentProgrammes[i] = ReadLine();

                        Write("Enter level: ");
                        studentLevels[i] = ReadLine();

                        currentStudentTotal = 0;

                        for (int j = 0; j < 5; j++)
                        {
                            bool validScoreEntered = false;

                            while (!validScoreEntered)
                            {
                                Write("Enter score for " + courses[j] + ": ");
                                rawInput = ReadLine();

                                if (double.TryParse(rawInput, out scoreInput) && scoreInput >= 0 && scoreInput <= 100)
                                {
                                    studentScores[i, j] = scoreInput;
                                    currentStudentTotal += scoreInput;
                                    validScoreEntered = true;
                                }
                                else
                                {
                                    WriteLine("Invalid score. Score must be between 0 and 100.");
                                }
                            }
                        }

                        //Store calculations
                        totalScores[i] = currentStudentTotal;
                        averageScores[i] = currentStudentTotal / 5.0;
                        currentAverage = averageScores[i];

                        //Assign Grade
                        if (currentAverage >= 80 && currentAverage <= 100) grades[i] = 'A';
                        else if (currentAverage >= 70) grades[i] = 'B';
                        else if (currentAverage >= 60) grades[i] = 'C';
                        else if (currentAverage >= 50) grades[i] = 'D';
                        else grades[i] = 'F';

                        //Assign Status
                        if (currentAverage >= 50) academicStatuses[i] = "Passed";
                        else academicStatuses[i] = "Failed";

                        WriteLine();
                    }

                    dataHasBeenEntered = true;
                    WriteLine("All student results entered successfully!\n");
                }
                else if (userChoice == "2")
                {
                    if (!dataHasBeenEntered)
                    {
                        WriteLine("No student records found. Please enter results first (Option 1).\n");
                    }
                    else
                    {
                        WriteLine("===== STUDENT RESULTS REPORT =====");
                        for (int i = 0; i < totalStudents; i++)
                        {
                            WriteLine("Student Name: " + studentNames[i]);
                            WriteLine("Student ID: " + studentIDs[i]);
                            WriteLine("Programme: " + studentProgrammes[i]);
                            WriteLine("Level: " + studentLevels[i]);

                            for (int j = 0; j < 5; j++)
                            {
                                WriteLine(courses[j] + ": " + studentScores[i, j]);
                            }

                            WriteLine("Total Score: " + totalScores[i]);
                            WriteLine("Average Score: " + Math.Round(averageScores[i], 1));
                            WriteLine("Grade: " + grades[i]);
                            WriteLine("Status: " + academicStatuses[i]);
                            WriteLine("-----------------------------------");
                        }
                        WriteLine();
                    }
                }
                else if (userChoice == "3")
                {
                    WriteLine("Thank you for using the Student Results Processing System.");
                    keepRunning = false;
                }
                else
                {
                    WriteLine("Invalid option. Please choose 1, 2, or 3.\n");
                }
            }
        }
    }
}