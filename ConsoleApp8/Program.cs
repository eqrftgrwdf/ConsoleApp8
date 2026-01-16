namespace ConsoleApp8
{
    public class MenuNext()
    {
        public static void NextClr()
        {
            Console.Write("\n> ");
            Console.ReadKey();
            Console.Clear();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "I like pizza and banana";

            ConsoleColor oldColor = Console.ForegroundColor;

            List<IPlugin> plugins = new List<IPlugin>();
            plugins.Add(new CensorPlugin());
            plugins.Add(new UpperPlugin());
            plugins.Add(new ReversePlugin());
            plugins.Add(new RandomColorPlugin());

            for (int i = 0; i < plugins.Count; i++)
            {
                text = plugins[i].Process(text);
            }

            Console.WriteLine(text);
            Console.ForegroundColor = oldColor;

            MenuNext.NextClr();

            MyCollection collection = new MyCollection();
            Stack<ICommand> history = new Stack<ICommand>();

            ICommand firstCommand = new AddCommand(collection, 5);
            firstCommand.Execute();
            history.Push(firstCommand);

            ICommand secondCommand = new AddCommand(collection, 10);
            secondCommand.Execute();
            history.Push(secondCommand);

            foreach (int item in collection.data)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();

            if (history.Count > 0)
            {
                ICommand last = history.Pop();
                last.Undo();
            }

            foreach (int item in collection.data)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();

            MenuNext.NextClr();

            ICache<int, int> cache = new MemoryCache<int, int>();

            int[] testValues = { 5, 7, 5, 7, 10 };

            for (int i = 0; i < testValues.Length; i++)
            {
                int val = testValues[i];
                int result;

                if (cache.Exist(val))
                {
                    result = cache.Get(val);
                    Console.WriteLine($"From cache: {val}^2 = {result}");
                }
                else
                {
                    Console.WriteLine($"Calculating {val}");
                    result = val * val;
                    cache.Set(val, result);
                    Console.WriteLine($"Calculated: {val}^2 = {result}");
                }
            }

            MenuNext.NextClr();

            Student s = new Student { Name = "Joe", Surname = "Due", BirthDate = DateTime.Now };
            Console.WriteLine(s.ToJson());

            Console.WriteLine();

            StudentJournal journal = new StudentJournal();
            Console.WriteLine(journal.ToJson());
        }
    }
}