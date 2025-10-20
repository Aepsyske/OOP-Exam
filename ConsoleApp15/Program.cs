using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject s1 = new Subject(101, "Math");
            Exam exam = new FinalExam(60, 2);

            exam.questions[0] = new QTrueOrFalse("Q1", "Is 2 * 2 = 5 ?", 5, false);
            exam.questions[1] = new QMcq("Q2", "Which From The Following Is Abnormal (Different)?",
                5, new Answers(4, "SqlServer"),
                    new Answers[] {
                    new Answers(1, "Java"),
                    new Answers(2, "C#"),
                    new Answers(3, "Python"),
                    new Answers(4, "SqlServer")
                });
                

            s1.Exam(exam);

            Console.WriteLine(s1);
            s1.SubjectExam.ShowExam();
        }
    }
}
