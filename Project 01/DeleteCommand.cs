namespace Project_01
{
    public class DeleteCommand : ICommand
    {
        private readonly Directory _parent;

        private readonly FileSystemItem _item;

        public DeleteCommand(Directory parent, FileSystemItem item)
        {
            _parent = parent;
            _item = item;
        }

        public void Execute()
        {
            _parent.Remove(_item);
        }

        public void Undo()
        {
            _parent.Add(_item);
        }
    }
}