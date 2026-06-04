namespace Project_01
{
    public interface ICommand
    {
        void Execute();

        void Undo();
    }
}