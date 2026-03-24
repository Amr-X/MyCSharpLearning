using ClassesLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using static System.Console;

namespace MultipleChoiceTest
{
    public class Program
    {
        class Application
        {
            static int NumberOfTestPapers { get; } = 2;


            // Should these methods be here or inside the classes them self as static?
            private static TestPaper CreateTestPaper()
            {
                WriteLine("Enter the title of the Test Paper: ");
                string title = ReadLine(); // Could check for validation here

                WriteLine("Enter Two Questions only: ");

                var questions = new List<IQuestion>();
                for (int i = 1; i <= 2; i++) // Magic Numbers?
                {
                    WriteLine(i);
                    var question = CreateQuestion();
                    questions.Add(question);
                }
                Clear();
                return new TestPaper(title, questions);
            }
            private static Question CreateQuestion()
            {
                WriteLine("Enter The Question: ");
                string questionTitle = ReadLine();

                WriteLine("Enter Options for Question: ");
                var options = new List<IOption>();
                for (int i = 0; i < Option.letters.Length; i++)
                {
                    var option = CreateOption(Option.letters[i]);
                    options.Add(option);
                }
                WriteLine("What is the correct answer for this question? (A-B-C-D)");
                char correctAnswer = ReadLine()[0]; // Check here - How to use Enum here?

                var question = new Question(questionTitle, options, correctAnswer);
                return question;
            }

            private static Option CreateOption(char optionLetter)
            {
                Write($"Enter Option {optionLetter}: ");
                string optionText = ReadLine();
                return new Option(optionText);
            }
            private static Student CreateStudent()
            {
                WriteLine("Enter Student Name: ");
                string studentName = ReadLine(); // validation?
                Clear();
                return new Student(studentName);
            }

            public static void Run()
            {

                // Program flow

                // 1. User creates two test papers
                // 2. Create Student
                // 2. Student Add test papers
                // 4. Student Takes Exam
                WriteLine("== Welcome to the Ultimate Test System == \n");


                TestPaper[] testPapers = new TestPaper[NumberOfTestPapers];
                WriteLine($"Creating {NumberOfTestPapers} Test Papers");  // Any number of test papers?

                for (int i = 0; i < testPapers.Length; i++)
                {
                    Write($"{i + 1}. ");
                    testPapers[i] = CreateTestPaper();
                }
                Clear();


                WriteLine("Entering Student Details: \n");
                Student student = CreateStudent();
                WriteLine($"Adding Test Papers to Student {student.StudentName}, ID: {student.StudentID} To Take Exam in.");
                foreach(var testPaper in testPapers) student.AddTestPaper(testPaper);
                Clear();

                // Student taking exam
                Write("Student Be Ready.");

                bool success = student.TakeExam();

                WriteLine($"Exam is done for student {student.StudentName}");
                WriteLine((success) ? "Passed" : "Failed");

                WriteLine("== Thank you for your time. Good Bye. == ");
                WriteLine("Press any key to continue..");
                ReadKey();
            }
        }
        static void Main(string[] args)
        {
            Application.Run();
        }
    }
}
