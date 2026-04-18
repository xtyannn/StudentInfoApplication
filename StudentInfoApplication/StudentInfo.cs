using System;

namespace StudentNamespace
{
    public class StudentInfo
    {
        private string studentId;
        private string lastName;
        private string firstName;

        public StudentInfo()
        {
            this.studentId = "";
            this.lastName = "";
            this.firstName = "";
        }

        public StudentInfo(string studentId, string lastName, string firstName)
        {
            this.studentId = studentId;
            this.lastName = lastName;
            this.firstName = firstName;
        }

        public string StudentID
        {
            get { return this.studentId; }
            set { this.studentId = value; }
        }

        public string LastName
        {
            get { return this.lastName; }
            set { this.lastName = value; }
        }

        public string FirstName
        {
            get { return this.firstName; }
            set { this.firstName = value; }
        }
    }
}