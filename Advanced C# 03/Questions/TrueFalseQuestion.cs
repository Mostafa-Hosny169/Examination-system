using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_system.Questions
{
    internal class TrueFalseQuestion: Question
    {

        #region prop

        public bool CorrectAnswer { get; set; }

        #endregion


        #region Ctor

        public TrueFalseQuestion(string header, string body, int mark, bool correctAnswer) : base(header, body, mark)
        {
            CorrectAnswer = correctAnswer;
        }

        #endregion


        #region Methods

        public override void DisplayQuestion()
        {
            Console.WriteLine($"[True / False] {Header} - {Mark} Marks");
            Console.WriteLine(Body);
            Console.WriteLine("Enter 'True' OR 'Flase'");
        }

        public override string ReadAnswerFromUser()
        {
           while(true)
            {
                Console.Write("Your Answer: ");
                string answer = Console.ReadLine().ToLower();
                if (string.IsNullOrEmpty(answer))
                {
                    Console.WriteLine(" Please enter 'True' or 'False'.");
                    continue;
                }

                if (answer == "true" || answer == "false")
                    return answer;
                
                else
                    Console.WriteLine("Invalid input. Please enter 'True' or 'False'.");
            }
        }

        public override bool CheckAnswer(string answer)
        {
           
            if (answer == "true")
            {
                if (CorrectAnswer)
                   return true;
                else
                    return false;
            }

            else
            {
                if (!CorrectAnswer)
                    return true;
                else
                    return false;
            } 
        }


        public override string GetCorrectAnswer()
        {
            return CorrectAnswer ? "True" : "False";
        }

        #endregion
    }
}
                                                   