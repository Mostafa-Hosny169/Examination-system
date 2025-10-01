using Examination_system.Exams;
using Examination_system.Questions;

namespace Examination_system
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var subject = new Subject("Object-Oriented Programming", "CS204");

          
            Exam exam = BuildFinalExam(subject);

            exam.StartExam();

            Console.WriteLine();
            Console.WriteLine("Press ENTER to exit...");
            Console.ReadLine();
        }

        private static Exam BuildPracticeExam(Subject subject)
        {
            Exam exam = new PracticeExam(subject, 30, 3);
            CreateQuestions(exam);
            return exam;
        }

        private static Exam BuildFinalExam(Subject subject)
        {
            var exam = new FinalExam(subject, 30, 3);
            CreateQuestions(exam);
            return exam;
        }

        private static void CreateQuestions(Exam exam)
        {
            exam.AddQuestion(new TrueFalseQuestion(
                header: "Encapsulation",
                body: "Encapsulation means bundling data with the methods that operate on that data.",
                mark: 2,
                correctAnswer: true));

            exam.AddQuestion(new ChooseOneQestion(
                header: "Inheritance",
                body: "Which keyword enables a class to inherit from a base class in C#?",
                mark: 3,
                options: new[] { "extends", "implements", ":", "inherit" },
                correctOptionIndex: 2));

            exam.AddQuestion(new ChooseAllQuestion(
                header: "Polymorphism Forms",
                body: "Select ALL valid forms of polymorphism in OOP.",
                mark: 4,
                options: new[] { "Overloading", "Overriding", "Inlining", "Composition" },
                correctOptionIndexes: new[] { 0, 1 }));
        }

    }
    
}
