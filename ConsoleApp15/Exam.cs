using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    internal abstract class Exam
    {
        public int Time { get; set; }
        public int NoQuestions { get; set; }
        public Question[] questions { get; set; }
        public Exam(int Time, int NoQuestions)
        {
            this.Time = Time;
            this.NoQuestions = NoQuestions;
            this.questions = new Question[NoQuestions];
        }

        public abstract void ShowExam();
    }
}
