using ModShop.Data;
using ModShop.Entities;
using ModShop.IServices;
using ModShop.Entities.OrderAggregates;

namespace ModShop.Services
{
    internal sealed class ProductService : IProductService
    {
        public readonly ModShopDbContext DBContext;
        private Guid id;

        public ProductService(ModShopDbContext DBContext)
        {
            this.DBContext = DBContext;
        }


        public Guid Create(string name, string description, int price, int discountprice, Guid categoryid, Guid brandid, bool isactive)
        {
            var product = Product.Create(name, description, price, discountprice, categoryid, brandid, isactive);
            DBContext.Products.Add(product);
            DBContext.SaveChanges();
            return product.Id;
        }

        public void Delete(Guid id)
        {
            var product = DBContext.Products.Where(p => p.Id == id).FirstOrDefault();
            DBContext.Products.Remove(product);
            DBContext.SaveChanges();
        }

        public Product? Get(Guid id)
        {
            var read = DBContext.Products.Where(r => r.Id == id).FirstOrDefault();
            return read;
        }

        public List<Product> GetAll()
        {
            var readall = DBContext.Products.ToList();
            return readall;
        }


        public List<Product> GetAllSpecialOffers()
        {
            var readall = DBContext.Products.Where(r => r.IsActive && r.DiscountPrice > 0 && r.DiscountPrice > r.Price).ToList();
            return readall;
        }
        public List<Product> GetAllLatestProducts()
        {
            var readall = DBContext.Products.Where(r => r.IsActive ).OrderByDescending(p => p.CreatedAt).ToList();
            return readall;
        }


        public Product? GetSpecialOffer(Guid id)
        {
            var read = DBContext.Products.Where(r => r.Id ==id && r.IsActive && r.DiscountPrice>0 && r.DiscountPrice>r.Price).FirstOrDefault();
            return read;
        }


        public void Update(Guid id, string name, string description, int price, int discountprice, Guid categoryid, Guid brandid, bool isactive)
        {
            var product = DBContext.Products.Where(p => p.Id == id).FirstOrDefault();
            product.Update(name,description,price,discountprice,categoryid,brandid,isactive);
            DBContext.Products.Update(product);
            DBContext.SaveChanges();
        }   

        public Product? GetNewestProduct(Guid id)
        {
            var read = DBContext.Products.Where(r => r.IsActive).FirstOrDefault();
            return read;
        }

        public List<Product> GetAllNewProducts()
        {
            var readall = DBContext.Products.Where(r => r.IsActive).OrderByDescending(p => p.CreatedAt).ToList();
            return readall;
        }

        public List<Product> GetAllBestSellingProducts()
        {
            var sales = DBContext.OrderDetails
                .Where(d => d.Order != null &&
                    (d.Order.Status == OrderStatus.Paid ||
                     d.Order.Status == OrderStatus.Processing ||
                     d.Order.Status == OrderStatus.Shipped ||
                     d.Order.Status == OrderStatus.Delivered))
                .GroupBy(d => d.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    TotalSold = g.Sum(d => d.Quantity)
                });

            var readall = sales
                .Join(
                    DBContext.Products.Where(p => p.IsActive),
                    sale => sale.ProductId,
                    product => product.Id,
                    (sale, product) => new
                    {
                        Product = product,
                        sale.TotalSold
                    })
                .OrderByDescending(x => x.TotalSold)
                .Select(x => x.Product)
                .ToList();

            return readall;
        }
        

        public Product? GetLatestProduct(Guid id)
        {
            var read = DBContext.Products.Where(r => r.Id == id).FirstOrDefault();
            return read;
        }
    }
}
