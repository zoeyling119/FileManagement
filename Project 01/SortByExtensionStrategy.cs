namespace Project_01
{
    public class SortByExtensionStrategy : ISortStrategy
    {
        public IEnumerable<FileSystemItem> Sort(IEnumerable<FileSystemItem> items, bool ascending = true)
        {
            return ascending ? items.OrderBy(x => Path.GetExtension(x.Name)) : items.OrderByDescending(x => Path.GetExtension(x.Name));
        }
    }
}