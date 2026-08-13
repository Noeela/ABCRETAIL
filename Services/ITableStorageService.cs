using Azure.Data.Tables;

namespace ABCRetail.Services
{
    // Generic CRUD contract over an Azure Table for any ITableEntity.
    public interface ITableStorageService<T> where T : class, ITableEntity, new()
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetAsync(string partitionKey, string rowKey);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(string partitionKey, string rowKey);
    }
}
