namespace Project_01
{
    public interface ISortStrategy
    {
        IEnumerable<FileSystemItem> Sort(IEnumerable<FileSystemItem> items, bool ascending = true);
    }
}