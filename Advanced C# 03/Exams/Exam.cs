using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examination_system.Questions;
namespace Examination_system.Exams;

internal abstract class Exam
{

    public Subject Subject { get; set; }
    public int TimeLimit { get; set; }
    public Question[] Questions { get; set; }

    public static int NumberOfQuestions { get; set; } = 0;

    public Exam(Subject subject, int timeLimit, int questionNumbers)
    {
        Subject = subject;
        TimeLimit = timeLimit;
        Questions= new Question[questionNumbers];
    }


    public abstract void ShowExam();

    public void AddQuestion(Question q)
    {
        if (q == null)
        {
            throw new ArgumentNullException();
        }
        else
        {
            if (NumberOfQuestions < Questions.Length)
            {
                Questions[NumberOfQuestions] = q;
                NumberOfQuestions++;
                
            }
            else
                throw new InvalidOperationException("Cannot add more questions, exam is full.");

        }
    }

    public int totalMarks()
    {
        int total = 0;
        foreach (var question in Questions)
        {
            total += question.Mark;
        }
        return total;
    }

    public void StartExam() 
    { 
        if(Questions == null || Questions.Length == 0)
        {
            Console.WriteLine("No questions available for the exam.");
            return;
        }

        Console.WriteLine($"Exam Subject: {Subject.SubjectName}");
        Console.WriteLine($"Time Limit: {TimeLimit} min");
        Console.WriteLine($"Questions:{NumberOfQuestions}  |  Total Marks: {totalMarks()}");
        Console.WriteLine("**************************************************************");
        ShowExam();
    }

}


