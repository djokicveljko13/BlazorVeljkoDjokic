using BlazorVeljkoDjokic.Data;
using BlazorVeljkoDjokic.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace BlazorVeljkoDjokic.Repository
{
    public class ShoppingCartRepository:IShoppingCartRepository
    {
        private readonly ApplicationDbContext _context;
        public ShoppingCartRepository(ApplicationDbContext applicationDbContext)
        {
            _context = applicationDbContext;
        }

        public async Task<bool> UpdateCartAsync(string userId, int productId, int count)
        {
            if (string.IsNullOrEmpty(userId))
                return false;




            var cart = await _context.ShoppingCart.FirstOrDefaultAsync(u =>
                u.UserId == userId && u.ProductId == productId);
            if (cart == null)
            {
                cart = new ShoppingCart()
                {
                    UserId = userId,
                    ProductId = productId,
                    Count = count
                };
                await _context.ShoppingCart.AddAsync(cart);
            }
            else
            {
                cart.Count += count;
                if(cart.Count <= 0)
                {
                    _context.ShoppingCart.Remove(cart);
                    return await _context.SaveChangesAsync() > 0;
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<ShoppingCart>> GetAllAsync(string userId)
        {
            return await _context.ShoppingCart.Where(u => u.UserId == userId).Include(u => u.Product).ToListAsync();

        }

        public async Task<bool> ClearCartAsync(string userId)
        {
            var CartItems = await _context.ShoppingCart.Where(u => u.UserId == userId).ToListAsync();
            _context.ShoppingCart.RemoveRange(CartItems);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
