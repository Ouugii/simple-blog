using dotnetAPIBlog.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
namespace dotnetAPIBlog.Services
{
    public class UserService
    {
        private readonly IMongoCollection<User> _users;
        public UserService(MongoDBSettings settings)
        {
            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);
            _users = database.GetCollection<User>("Users");
        }
        public async Task<User> Register(User user)
        {
            await _users.InsertOneAsync(user);
            return user;
        }

        // search user username
        public async Task<User?> GetByUsername(string username) =>
            await _users.Find(u => u.Username == username).FirstOrDefaultAsync();
        //vip
        public async Task UpdateRoleAsync(string username, string newRole)
        {
            var update = Builders<User>.Update.Set(u => u.Role, newRole);
            await _users.UpdateOneAsync(u => u.Username == username, update);
        }

    }
}
