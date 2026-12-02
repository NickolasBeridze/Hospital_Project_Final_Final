using Hospital_Project.Models;

namespace Hospital_Project.Interfaces
{
    public interface IHistoryRepository : IRepository<Appointment>
    {
        Task AddRangeAsync(List<Appointment> records);
    }
}
