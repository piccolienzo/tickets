using System.Text.Json;
using Backend.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Backend.Repositories
{
    public interface IRepository<T> where T : class, IIdentifiable
    {
        Task<List<T>> GetAllAsync();
        Task<T?> GetByIdAsync(string id);
        Task CreateAsync(T entity);
        Task UpdateAsync(string id, T entity);
        Task DeleteAsync(string id);
    }

    // 1. Implementación con MongoDB
    public class MongoRepository<T> : IRepository<T> where T : class, IIdentifiable
    {
        private readonly IMongoCollection<T> _collection;

        public MongoRepository(IMongoDatabase database, string collectionName)
        {
            _collection = database.GetCollection<T>(collectionName);
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task<T?> GetByIdAsync(string id)
        {
            return await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreateAsync(T entity)
        {
            if (string.IsNullOrEmpty(entity.Id))
            {
                entity.Id = ObjectId.GenerateNewId().ToString();
            }
            await _collection.InsertOneAsync(entity);
        }

        public async Task UpdateAsync(string id, T entity)
        {
            entity.Id = id;
            await _collection.ReplaceOneAsync(x => x.Id == id, entity);
        }

        public async Task DeleteAsync(string id)
        {
            await _collection.DeleteOneAsync(x => x.Id == id);
        }
    }

    // 2. Implementación de Fallback Local usando archivos JSON
    public class JsonRepository<T> : IRepository<T> where T : class, IIdentifiable
    {
        private readonly string _filePath;
        private static readonly object _fileLock = new object();
        private readonly string _typeName;

        public JsonRepository(string baseDataPath)
        {
            _typeName = typeof(T).Name.ToLower() + "s";
            _filePath = Path.Combine(baseDataPath, $"{_typeName}.json");

            if (!Directory.Exists(baseDataPath))
            {
                Directory.CreateDirectory(baseDataPath);
            }

            if (!File.Exists(_filePath))
            {
                lock (_fileLock)
                {
                    File.WriteAllText(_filePath, "[]");
                }
            }
        }

        private List<T> ReadFromFile()
        {
            lock (_fileLock)
            {
                if (!File.Exists(_filePath)) return new List<T>();
                var json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
            }
        }

        private void WriteToFile(List<T> items)
        {
            lock (_fileLock)
            {
                var json = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
        }

        public Task<List<T>> GetAllAsync()
        {
            return Task.FromResult(ReadFromFile());
        }

        public Task<T?> GetByIdAsync(string id)
        {
            var items = ReadFromFile();
            var item = items.FirstOrDefault(x => x.Id == id);
            return Task.FromResult(item);
        }

        public Task CreateAsync(T entity)
        {
            if (string.IsNullOrEmpty(entity.Id))
            {
                entity.Id = ObjectId.GenerateNewId().ToString();
            }

            var items = ReadFromFile();
            items.Add(entity);
            WriteToFile(items);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(string id, T entity)
        {
            entity.Id = id;
            var items = ReadFromFile();
            var index = items.FindIndex(x => x.Id == id);
            if (index != -1)
            {
                items[index] = entity;
                WriteToFile(items);
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(string id)
        {
            var items = ReadFromFile();
            var item = items.FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                items.Remove(item);
                WriteToFile(items);
            }
            return Task.CompletedTask;
        }
    }
}
