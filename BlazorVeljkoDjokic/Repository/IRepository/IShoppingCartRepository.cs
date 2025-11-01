using BlazorVeljkoDjokic.Data;

namespace BlazorVeljkoDjokic.Repository.IRepository
{
    public interface IShoppingCartRepository
    {
        public Task<bool> UpdateCartAsync(string userId, int productId, int count); 
        public Task<IEnumerable<ShoppingCart>> GetAllAsync(string userId);
        public Task<bool> ClearCartAsync(string userId);


    }
}
