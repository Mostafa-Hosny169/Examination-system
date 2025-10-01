using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_system.Questions
{
    internal class ChooseAllQuestion: Question
    {
        #region Prop
        public string[] Options { get; set; }
        public int[] CorrectOptionIndexes { get; set; }

        #endregion


        #region Ctor
        public ChooseAllQuestion(string header, string body, int mark) : base(header, body, mark)
        {
        }

        public ChooseAllQuestion(string header, string body, int mark, string[] options, int[] correctOptionIndexes) : base(header, body, mark)
        {
            Options = options;
            CorrectOptionIndexes = correctOptionIndexes;
        } 
        #endregion


        #region Methods
        public override void DisplayQuestion()
        {
            Console.WriteLine($"[Choose] {Header} - {Mark} Marks");
            Console.WriteLine(Body);
            for (int i = 0; i < Options.Length; i++)
            {
                Console.Write($"{i + 1}. {Options[i]} \t");
            }
            Console.WriteLine();
            Console.Write("Select ALL the Answers Like This (1,2,3) dont Make Space beetween Numbers: ");
        }

        public override string ReadAnswerFromUser()
        {

            while (true)
            {
                string answer = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(answer))
                {
                    Console.WriteLine("Please Enter Answer From This Choices");
                    continue;
                }

                return answer;
            }
        }

        public override bool CheckAnswer(string answer)
        {
            string[] answerIndexes = answer.Split(',');
            int count = 0;

            for (int i = 0; i < answerIndexes.Length; i++)
                for (int j = 0; j < CorrectOptionIndexes.Length; j++)
                    if (int.TryParse(answerIndexes[i], out int answerIndex))
                    {
                        answerIndex--;
                        if (answerIndex < 0 || answerIndex >= Options.Length)
                        {
                            Console.WriteLine("Invalid Answer");
                            return false;
                        }
                        if (answerIndex == CorrectOptionIndexes[j])
                            count++;
                    }


            if (count == CorrectOptionIndexes.Length)
                return true;
         
            return false;
           
        }

        public override string GetCorrectAnswer()
        {
            string correctAnswer="" ;
            for (int i = 0; i < CorrectOptionIndexes.Length; i++)
            {
                 correctAnswer += $"{CorrectOptionIndexes[i] + 1}- {Options[ CorrectOptionIndexes[i] ]}    &\t";
                
            }
            return correctAnswer;
        }
        #endregion
    }
}
