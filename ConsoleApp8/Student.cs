namespace ConsoleApp8
{
    internal class Student : IComparable, ICloneable, IJson
    {
        public Guid Id { get; private set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime BirthDate { get; set; }
        public Student()
        {
            Id = Guid.NewGuid();
            Name = string.Empty;
            Surname = string.Empty;
        }
        public Student(string name, string surname)
        {
            Id = Guid.NewGuid();
            Name = name;
            Surname = surname;
        }
        public void Print()
        {
            Console.WriteLine(@$"
StudentId: {Id}
Name: {Name}
Surname: {Surname}
BirthDate: {BirthDate}
");
        }
        public override string ToString()
        {
            return $"Student: {Id}";
        }
        public string ToJson()
        {
            return
    $@"{{
  ""Id"" : ""{Id}"",
  ""Name"" : ""{Name}"",
  ""Surname"" : ""{Surname}"",
  ""BirthDate"" : ""{BirthDate:dd-MM-yyyy}""
}}";
        }
        public int CompareTo(object? obj)
        {
            if (obj is Student student)
            {
                Console.WriteLine("Compare: {0} and {1}", BirthDate, student.BirthDate);
                return BirthDate.CompareTo(student.BirthDate);
            }
            throw new NotImplementedException("Use only Student");
        }
        public object Clone()
        {
            Student temp = (Student)this.MemberwiseClone();
            return temp;
        }
    }
}