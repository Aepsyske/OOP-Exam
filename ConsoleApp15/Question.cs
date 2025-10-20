using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    internal abstract class Question : ICloneable, IComparable<Question>
    {
        public string header { get; set; }
        public string body { get; set; }
        public double Mark { get; set; }
        public Answers answer { get; set; }
        public Answers[] AnswerList {  get; set; }
        public Question(string header, string body, double Mark, Answers answer, Answers[] AnswerList)
        {
            this.header = header;
            this.body = body;
            this.Mark = Mark;
            this.answer = answer;
            this.AnswerList = AnswerList;
        }

        public abstract void ShowQuestion();

        public override string ToString()
        {
            return $"{header}\n{body}\nMark : {Mark}";
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        public int CompareTo(Question other)
        {
            return this.Mark.CompareTo(other.Mark);
        }
    }
}
