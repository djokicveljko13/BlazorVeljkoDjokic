using BlazorVeljkoDjokic.Data;

namespace BlazorVeljkoDjokic.Repository.IRepository
{
    public interface IOrderRepositorz
    {
        public Task<OrderHeader> CreateAsync(OrderHeader orderHeader);
        public Task<OrderHeader> GetAsyncTask(int id);
        public Task<IEnumerable<OrderHeader>> GetAllAsync(string? userId = null);

        public Task<OrderHeader> UpdateAsync(int orederId,string status);
    }
}
