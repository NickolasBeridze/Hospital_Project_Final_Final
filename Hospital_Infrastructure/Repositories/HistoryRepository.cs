using Hospital_Project.Interfaces;
using Hospital_Project.Models;
using Hospital_Project.Services;

namespace Hospital_Project.Repositories
{
    public class HistoryRepository : JsonRepository<Appointment>, IHistoryRepository
    {
        public HistoryRepository() : base(FileService.HistoryPath)
        {
        }

        public async Task AddRangeAsync(List<Appointment> records)
        {
            List<Appointment> history = await GetAllAsync();
            history.AddRange(records);
            await SaveAllAsync(history);
        }
    }
}
