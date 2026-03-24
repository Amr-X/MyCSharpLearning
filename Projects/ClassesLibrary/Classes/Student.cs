using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace ClassesLibrary
{
    public class Student : IStudent
    {
        private uint m_studentId = 1000;
        public uint StudentID { get; set; }
        public string StudentName { get; set; }
        public List<ITestPaper> TestPapers { get; set; }

        public Student(string studentName)
        {
            StudentID = m_studentId++;
            StudentName = studentName;
            TestPapers = new List<ITestPaper>(); // Static maxTestNumber = 2???
        }

        // Should Student display everything manually? I'm guessing no
        public bool TakeExam()
        {
            int totalRightAnswer = 0;
            int totalQuestions = 0;
            foreach (ITestPaper p in TestPapers) totalQuestions =+ p.Questions.Count;

            foreach(TestPaper testPaper in TestPapers)
            {
                WriteLine($"Paper Id: {testPaper.TestPaperID}\tTitle: {testPaper.TestPaperTitle}");


                int currentQuestionNumber = 1;
                WriteLine("Answer the following questions (A-B-C-D)");
                foreach(Question question in testPaper.Questions)
                {
                    WriteLine($"{currentQuestionNumber}. {question.QuestionText}");
                    foreach(Option option in question.Options)
                    {
                        WriteLine(option.OptionCharacter + ". " +option.OptionText);
                    }
                    char result = ReadLine()[0]; // Don't like that 
                    question.StudentAnswer = result; // Don't like that 
                    if (result != question.Answer)
                    {
                       WriteLine($"Wrong Answer XX - Right Answer is {question.Answer}");
                    }
                    else
                    {
                        totalRightAnswer++;
                        WriteLine("Right Answer! - Good Job!!");
                    }
                }
                Clear();
            }
            // After All Test Papers
            WriteLine($"You Grade in this Exam: ({totalRightAnswer}/{totalQuestions})");

            // Clear all test papers for Student
            WriteLine("All Tests for Student is cleared");
            TestPapers.Clear();

            return ((totalRightAnswer/totalQuestions) * 100 >= 50);
        }

        public void AddTestPaper(ITestPaper testPaper) => TestPapers.Add(testPaper);  
    }
}
