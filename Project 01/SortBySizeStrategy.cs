namespace Project_01
{
    public class SortBySizeStrategy : ISortStrategy
    {
        public IEnumerable<FileSystemItem> Sort(IEnumerable<FileSystemItem> items, bool ascending = true)
        {
            return ascending ? items.OrderBy(x => x.CalculateTotalSize(false)) : items.OrderByDescending(x => x.CalculateTotalSize(false));
        }
    }
}