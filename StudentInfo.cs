using System;

namespace StudentNamespace
{
    public class StudentInfo
    {
        [cite_start]// Encapsulation: Private instance variables [cite: 27]
        private string studentId;
        private string lastName;
        private string firstName;

        [cite_start]// Overloaded Constructor 1: No arguments [cite: 27]
        public StudentInfo()
        {
            this.studentId = "";
            this.lastName = "";
            this.firstName = "";
        }

        [cite_start]// Overloaded Constructor 2: With arguments using 'this' keyword 
        public StudentInfo(string studentId, string lastName, string firstName)
        {
            this.studentId = studentId;
            this.lastName = lastName;
            this.firstName = firstName;
        }

        [cite_start]// Properties with get and set methods [cite: 28]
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