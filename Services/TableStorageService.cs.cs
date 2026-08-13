using Azure.Data.Tables;

namespace ABCRetail.Services
{
    public class TableStorageService<T> : ITableStorageService<T>
        where T : class, ITableEntity, new()
    {
        private readonly TableClient _tableClient;

        public TableStorageService(TableServiceClient tableServiceClient)
        {
            _tableClient = tableServiceClient.GetTableClient(GetTableName());
        }

        private static string GetTableName()
        {
            return typeof(T).Name;
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            var results = new List<T>();

            await foreach (var entity in _tableClient.QueryAsync<T>())
            {
                results.Add(entity);
            }

            return results;
        }

        public async Task<T?> GetAsync(string partitionKey, string rowKey)
        {
            try
            {
                var response = await _tableClient.GetEntityAsync<T>(
                    partitionKey,
                    rowKey);

                return response.Value;
            }
            catch (Azure.RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }

        public async Task AddAsync(T entity)
        {
            await _tableClient.AddEntityAsync(entity);
        }

        public async Task UpdateAsync(T entity)
        {
            await _tableClient.UpdateEntityAsync(
                entity,
                entity.ETag,
                TableUpdateMode.Replace);
        }

        public async Task DeleteAsync(string partitionKey, string rowKey)
        {
            await _tableClient.DeleteEntityAsync(
                partitionKey,
                rowKey);
        }
    }
}