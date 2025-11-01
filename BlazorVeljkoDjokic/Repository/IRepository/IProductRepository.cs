using BlazorVeljkoDjokic.Data;

namespace BlazorVeljkoDjokic.Repository.IRepository
{
    public interface IProductRepository
    {
        public Product Create(Product obj);
        public Product Update(Product obj);
        public bool Delete(int id);

        public Product Get(int id);

        public IEnumerable<Product> GetAll();

    }
}
