using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    internal class Answers
    {
        public int AnswerID { get; set; }
        public string AnswerText { get; set; }
        public Answers(int AnswerID,  string AnswerText)
        {
            this.AnswerID = AnswerID;
            this.AnswerText = AnswerText;
        }
        public override string ToString()
        {
            return $"Answer ID : [{AnswerID}]\nAnswer Text : [{AnswerText}]";
        }
    }
}
