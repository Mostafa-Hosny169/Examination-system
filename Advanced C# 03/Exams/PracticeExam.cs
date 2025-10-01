using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_system.Exams
{
    internal class PracticeExam : Exam
    {
        public PracticeExam(Subject subject, int timeLimit, int questionNumbers) : base(subject, timeLimit, questionNumbers) {}

        public override void ShowExam()
        {
            int score = 0;

            for (int i = 0; i < Questions.Length; i++)
            {
                Console.WriteLine();
                Console.WriteLine($"Q{i+1}/{Questions.Length}");
                Questions[i].DisplayQuestion();
                string answer = Questions[i].ReadAnswerFromUser();
                bool isCorrect = Questions[i].CheckAnswer(answer);
                if (isCorrect)
                    score += Questions[i].Mark;
            }

            Console.WriteLine();
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine("Practice Exam Review - Correct Answers");
            for (int i = 0; i < Questions.Length; i++)
            {
                Console.WriteLine($"Q{i+1}: Correct -> {Questions[i].GetCorrectAnswer()}");
            }
            Console.WriteLine("-----------------------------------------------------");
            Console.WriteLine($"Your Score: {score} / {totalMarks()}");
        }
    }
}
