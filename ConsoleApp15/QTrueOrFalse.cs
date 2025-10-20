using System;

namespace ConsoleApp15
{
    internal class QTrueOrFalse : Question
    {
        public QTrueOrFalse(string header, string body, double mark, bool choice)
            : base(header, body, mark,
                  choice ? new Answers(1, "True") : new Answers(2, "False"), 
                  new Answers[]                                               
                  {
                      new Answers(1, "True"),
                      new Answers(2, "False")
                  })
        { }

        public override void ShowQuestion()
        {
            Console.WriteLine(ToString());
            foreach(var ans in AnswerList)
            {
                Console.WriteLine(ans);
            }
        }
    }
}
