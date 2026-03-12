using System;

namespace MoviesAPI.Services
{
    public interface ICrudService<T,ID>
    {
        public Task<IEnumerable<T>> GetAllAsync();
        public Task<T> GetByIdAsync(ID id);

        public Task AddAsync(T entity);

        public Task UpdateAsync(T entity);
    }
}
