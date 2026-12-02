namespace Hospital_Project.Interfaces
{
    public interface IRepository<TItem>
    {
        Task<List<TItem>> GetAllAsync();

        Task SaveAllAsync(List<TItem> items);
    }
}
