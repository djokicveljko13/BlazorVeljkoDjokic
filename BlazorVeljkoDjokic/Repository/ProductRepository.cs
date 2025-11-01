using BlazorVeljkoDjokic.Data;
using BlazorVeljkoDjokic.Repository.IRepository;

namespace BlazorVeljkoDjokic.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _db;

        public ProductRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Product Create(Product obj)
        {
            _db.Product.Add(obj);
            _db.SaveChanges();
            return obj;
        }

        public Product Update(Product obj)
        {
            var objFromDb = _db.Product.FirstOrDefault(u => u.Id == obj.Id);
            if (objFromDb is not null)
            {
                objFromDb.Name = obj.Name;
                objFromDb.Price = obj.Price;
                objFromDb.Description = obj.Description;
                objFromDb.SpecialTag = obj.SpecialTag;
                objFromDb.CategoryId = obj.CategoryId;
                objFromDb.ImageUrl = obj.ImageUrl;

                _db.Product.Update(objFromDb);
                _db.SaveChanges();
                return objFromDb;
            }

            return new Product();
        }

        public bool Delete(int id)
        {
            var obj = _db.Product.FirstOrDefault(u => u.Id == id);
            if (obj != null)
            {
                _db.Product.Remove(obj);
                return _db.SaveChanges() > 0;
            }

            return false;
        }

        public Product Get(int id)
        {
            var obj = _db.Product.FirstOrDefault(u => u.Id == id);
            if (obj != null)
            {
                return obj;
            }
            return new Product();
        }
         
        public IEnumerable<Product> GetAll()
        {
            return _db.Product.ToList();
        }
    }
}