using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_system.Exams
{
    internal class FinalExam : Exam
    {
        public FinalExam(Subject subject, int timeLimit, int questionNumbers) : base(subject, timeLimit, questionNumbers)
        {
        }

        public override void ShowExam()
        {
            int score = 0;
            for (int i = 0; i < Questions.Length; i++)
            {
                Console.WriteLine();
                Console.WriteLine($"Q{i + 1}/{Questions.Length}");
                Questions[i].DisplayQuestion();
                var ans = Questions[i].ReadAnswerFromUser();
                bool isCorrect = Questions[i].CheckAnswer(ans);
                if (isCorrect) score += Questions[i].Mark;
            }

            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine("Exam submitted. (Final Exam mode hides correct answers.)");
            Console.WriteLine($"Your Score: {score} / {totalMarks()}");
        }
    }
}
