using System.Collections;

namespace ConsoleApp8
{
    internal class StudentJournal : IEnumerable, IJson
    {
        Random r;
        public Student[] students { get; private set; }
        public StudentJournal()
        {
            r = new Random();
            students = new Student[] {
                new Student
                {
                    Name="John",
                    Surname="Miller",
                    BirthDate= new DateTime(1997,3, 12)
                },
                new Student
                {
                    Name="Billy",
                    Surname="Mayson",
                    BirthDate= new DateTime(
                        r.Next(1990, 2015), 
                        r.Next(1,13),
                        r.Next(1, 25))
                },
                new Student
                {
                    Name="Steve",
                    Surname="Carlson",
                    BirthDate= new DateTime(
                        r.Next(1990, 2015),
                        r.Next(1,13),
                        r.Next(1, 25))
                },
                new Student
                {
                    Name="Mike",
                    Surname="Tyson",
                    BirthDate= new DateTime(
                        r.Next(1990, 2015),
                        r.Next(1,13),
                        r.Next(1, 25))
                },
            };
        }
        public void Sort(IComparer? comparer=null)
        {
            if (comparer != null)
            {
                Array.Sort(students, comparer);
            }
            else Array.Sort(students);
        }
        public string ToJson()
        {
            string result = "[\n";
            for (int i = 0; i < students.Length; i++)
            {
                result += " " + students[i].ToJson().Replace("\n", "\n ");
                if (i < students.Length - 1) { 
                    result += ",\n";
                }
            }
            result += "\n]";
            return result;
        }
        public IEnumerator GetEnumerator()
        {
            return students.GetEnumerator();
        }
    }
}