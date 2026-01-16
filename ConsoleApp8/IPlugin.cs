namespace ConsoleApp8
{
    interface IPlugin
    {
        string Process(string text);
    }
    class UpperPlugin : IPlugin
    {
        public string Process(string text)
        {
            return text.ToUpper();
        }
    }
    class CensorPlugin : IPlugin
    {
        public string Process(string text)
        {
            string[] banWords = { "pizza", "banana", "orange" };
            for (int i = 0; i < banWords.Length; i++)
            {
                text = text.Replace(banWords[i], "*");
            }
            return text;
        }
    }
    class ReversePlugin : IPlugin
    {
        public string Process(string text)
        {
            char[] arr = text.ToCharArray();
            Array.Reverse(arr);
            return new string(arr);
        }
    }
    class RandomColorPlugin : IPlugin
    {
        public string Process(string text)
        {
            Random r = new Random();
            Console.ForegroundColor = (ConsoleColor)r.Next(1, 16);
            return text;
        }
    }
}