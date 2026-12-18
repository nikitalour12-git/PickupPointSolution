using Microsoft.Data.SqlClient;
using Xunit;

namespace PickupPointApp.Tests
{
    public class ProductRepositoryTests : System.IDisposable
    {
        private readonly TestDb _db = new TestDb();
        public void Dispose() { _db.Dispose(); }

        [Fact]
        public void Add_Then_GetById_Returns_Product()
        {
            var p = _db.MakeProduct(249.90m);
            int id = _db.Products.Add(p);
            var loaded = _db.Products.GetById(id);
            Assert.Equal(p.Name, loaded.Name);
            Assert.Equal(p.Article, loaded.Article);
            Assert.Equal(249.90m, loaded.Price);
            _db.Products.Delete(id);
        }

        [Fact]
        public void GetAll_Contains_AddedProduct()
        {
            int id = _db.NewProduct();
            Assert.Contains(_db.Products.GetAll(), x => x.ProductId == id);
        }

        [Fact]
        public void Update_Changes_Product()
        {
            int id = _db.NewProduct();
            var p = _db.Products.GetById(id);
            p.Price = 555.50m;
            _db.Products.Update(p);
            Assert.Equal(555.50m, _db.Products.GetById(id).Price);
        }

        [Fact]
        public void Delete_Removes_Product()
        {
            int id = _db.Products.Add(_db.MakeProduct());
            _db.Products.Delete(id);
            Assert.Null(_db.Products.GetById(id));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void Add_NonPositivePrice_ThrowsSqlException(int price)
        {
            Assert.Throws<SqlException>(() => _db.Products.Add(_db.MakeProduct(price)));
        }

        [Fact]
        public void Add_DuplicateArticle_ThrowsSqlException()
        {
            int id = _db.NewProduct();
            var dup = _db.MakeProduct();
            dup.Article = _db.Products.GetById(id).Article;
            Assert.Throws<SqlException>(() => _db.Products.Add(dup));
        }
    }
}
