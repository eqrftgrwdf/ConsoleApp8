namespace ConsoleApp8
{
    interface ICommand
    {
        void Execute();
        void Undo();
    }
    class MyCollection
    {
        public List<int> data = new List<int>();
    }
    class AddCommand : ICommand
    {
        private MyCollection _collection;
        private int _value;
        public AddCommand(MyCollection collection, int value)
        {
            _collection = collection;
            _value = value;
        }
        public void Execute()
        {
            _collection.data.Add(_value);
        }
        public void Undo()
        {
            _collection.data.Remove(_value);
        }
    }
}