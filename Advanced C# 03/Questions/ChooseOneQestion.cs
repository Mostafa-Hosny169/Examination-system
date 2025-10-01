using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_system.Questions
{
    internal class ChooseOneQestion : Question
    {

        #region Property

        public string[] Options { get; set; }
        public int CorrectOptionIndex { get; set; }

        #endregion


        #region Ctor

        public ChooseOneQestion(string header, string body, int mark) : base(header, body, mark)
        {
        }
        public ChooseOneQestion(string header, string body, int mark, string[] options, int correctOptionIndex) : base(header, body, mark)
        {
            Options = options;
            CorrectOptionIndex = correctOptionIndex;
        }

        #endregion




        public override void DisplayQuestion()
        {
            Console.WriteLine($"[Choose] {Header} - {Mark} Marks");
            Console.WriteLine(Body);
            for (int i = 0; i < Options.Length; i++)
            {
                Console.Write($"{i + 1}. {Options[i]} \t");
            }
            Console.WriteLine();
            Console.Write("Select One Option By Number: ");
        }

        public override string ReadAnswerFromUser()
        {
         
            while (true)
            {
                int.TryParse(Console.ReadLine(), out int answerIndex);
                answerIndex--;
                if (answerIndex >= 0 && answerIndex < Options.Length)
                {
                    return answerIndex.ToString();
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid option number.");
                    continue;
                }
            }
        }

        public override bool CheckAnswer(string answer)
        {
            int answerIndex = int.Parse(answer);

            if (answerIndex == CorrectOptionIndex)
                return true;

            return false;
        }


        public override string GetCorrectAnswer()
        {
            return $"{CorrectOptionIndex + 1}- {Options[CorrectOptionIndex]}";
        }


    


    }
}
