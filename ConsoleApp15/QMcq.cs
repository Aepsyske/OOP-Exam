using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    internal class QMcq : Question
    {
        public QMcq(string header, string body, double Mark, Answers answer, Answers[] AnswerList) : base(header, body, Mark, answer, AnswerList)
        { }
        
        public override void ShowQuestion()
        {
            Console.WriteLine(ToString());
            foreach(var answer in AnswerList)
            {
                Console.WriteLine(answer);
            }
        }
    }
}
