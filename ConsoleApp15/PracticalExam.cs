using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    internal class PracticalExam : Exam
    {
        public PracticalExam(int Time, int NoQuestions) : base(Time, NoQuestions)
        { }

        public override void ShowExam()
        {
            Console.WriteLine("\n||Practical Exam||");
            double total = 0, s = 0;
            foreach(var q in questions)
            {
                q.ShowQuestion();
                Console.Write("Answer : ");
                int n = int.Parse(Console.ReadLine() ?? "0");

                if (n == 0) { Console.WriteLine("Invalid Choice.\n"); }
                else
                if (q.AnswerList[n - 1].AnswerText == q.answer.AnswerText)
                    total += q.Mark;

                s += q.Mark;
            }

            Console.WriteLine($"\n Total Marks :{total}");
            Console.WriteLine("Correct Answers");
            foreach(var q in questions)
            {
                Console.WriteLine($"{q.body} => Answer : {q.answer.AnswerText}");
            }
        }
    }
}
