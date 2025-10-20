using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    internal class Subject
    {
        public int SubjectID { get; set; }
        public string SubjectName { get; set; }
        public Exam SubjectExam { get; set; }
        public Subject(int SubjectID,  string SubjectName)
        {
            this.SubjectID = SubjectID;
            this.SubjectName = SubjectName;
        }
        public void Exam(Exam exam)
        {
            SubjectExam = exam;
        }
        public override string ToString()
        {
            return $"Subject ID : [{SubjectID}]\nSubject Name : [{SubjectName}]";
        }
    }
}
