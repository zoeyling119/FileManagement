namespace Project_01
{
    public class CommandManager
    {
        private readonly Stack<ICommand> undoStack = new();

        private readonly Stack<ICommand> redoStack = new();

        public void Execute(ICommand command)
        {
            command.Execute();

            undoStack.Push(command);

            redoStack.Clear();
        }

        public void Undo()
        {
            if (undoStack.Count == 0)
                return;

            var cmd = undoStack.Pop();

            cmd.Undo();

            redoStack.Push(cmd);
        }

        public void Redo()
        {
            if (redoStack.Count == 0)
                return;

            var cmd = redoStack.Pop();

            cmd.Execute();

            undoStack.Push(cmd);
        }
    }
}