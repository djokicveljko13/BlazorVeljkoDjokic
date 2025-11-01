using BlazorVeljkoDjokic.Data;
using BlazorVeljkoDjokic.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace BlazorVeljkoDjokic.Repository
{
    public class OrderRepositorycs: IOrderRepositorz{
        private readonly ApplicationDbContext _db;

        public OrderRepositorycs(ApplicationDbContext dbContext)
        {
            _db = dbContext;
        }
        public async Task<OrderHeader> CreateAsync(OrderHeader orderHeader)
        {
            orderHeader.OrderDate = DateTime.Now;
            await _db.OrderHeaders.AddAsync(orderHeader);
            await _db.SaveChangesAsync();
            return orderHeader;

        }

        public async Task<OrderHeader> GetAsyncTask(int id)
        {
            return await _db.OrderHeaders.Include(u => u.OrderDetails).FirstOrDefaultAsync(u => u.Id == id);

        }

        public async Task<IEnumerable<OrderHeader>> GetAllAsync(string? userId = null)
        {
            if (!string.IsNullOrEmpty(userId))
            {
                return await _db.OrderHeaders.Where(u=>u.UserId==userId).ToListAsync();
            }

            return await _db.OrderHeaders.ToListAsync();
        }

        public async Task<OrderHeader> UpdateAsync(int orederId, string status)
        {
            var orderHeader = _db.OrderHeaders.FirstOrDefault(u => u.Id == orederId);
            if(orderHeader != null)
            {
                orderHeader.Status = status;
                await _db.SaveChangesAsync();
               
            }
            return orderHeader;
        }
    }
}
