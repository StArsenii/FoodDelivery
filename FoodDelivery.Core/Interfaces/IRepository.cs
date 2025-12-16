namespace FoodDelivery.Core.Interfaces
{
    // T - це будь-яка наша сутність (Restaurant, Order тощо)
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
    }
}