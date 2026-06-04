namespace Project_01
{
    public class SortByNameStrategy : ISortStrategy
    {
        public IEnumerable<FileSystemItem> Sort(IEnumerable<FileSystemItem> items, bool ascending = true)
        {
            return ascending ? items.OrderBy(x => x.Name) : items.OrderByDescending(x => x.Name);
        }
    }
}