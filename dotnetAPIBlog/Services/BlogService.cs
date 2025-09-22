using dotnetAPIBlog.Models;
using MongoDB.Driver;

namespace dotnetAPIBlog.Services
{
    public class BlogService
    {
        private readonly IMongoCollection<Blog> _blogs;

        public BlogService(MongoDBSettings settings)
        {
            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);
            _blogs = database.GetCollection<Blog>(settings.BlogCollectionName);
        }

        // Lấy tất cả blog
        public async Task<List<Blog>> GetAsync() =>
            await _blogs.Find(b => true).ToListAsync();

        // Lấy blog theo id
        public async Task<Blog?> GetAsync(string id) =>
            await _blogs.Find(b => b.Id == id).FirstOrDefaultAsync();

        // Thêm blog
        public async Task<Blog> CreateAsync(Blog blog)
        {
            await _blogs.InsertOneAsync(blog);
            return blog;
        }

        // Update blog
        public async Task UpdateAsync(string id, Blog blogIn) =>
            await _blogs.ReplaceOneAsync(b => b.Id == id, blogIn);

        // Xóa blog
        public async Task RemoveAsync(string id) =>
            await _blogs.DeleteOneAsync(b => b.Id == id);
    }
}
