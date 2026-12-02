using Hospital_Project.Helpers;
using Hospital_Project.Interfaces;
using Hospital_Project.Services;
using System.Text.Json;

namespace Hospital_Project.Repositories
{
    // Base class: stores a list of items in one JSON file.
    public abstract class JsonRepository<TItem> : IRepository<TItem>
    {
        private readonly string path;

        protected JsonRepository(string path)
        {
            this.path = path;
        }

        public virtual async Task<List<TItem>> GetAllAsync()
        {
            string? content = await FileService.ReadAsync(path);

            if (string.IsNullOrWhiteSpace(content))
                return new List<TItem>();

            try
            {
                return JsonHelper.Deserialize<List<TItem>>(content) ?? new List<TItem>();
            }
            catch (JsonException)
            {
                DataService.HandleDamagedFile(path);
                return new List<TItem>();
            }
        }

        public virtual async Task SaveAllAsync(List<TItem> items)
        {
            await FileService.WriteAsync(path, JsonHelper.Serialize(items));
        }
    }
}
