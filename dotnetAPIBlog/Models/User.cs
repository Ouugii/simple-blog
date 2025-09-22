using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace dotnetAPIBlog.Models
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonElement("username")]
        public string Username { get; set; } = null!;

        [BsonElement("passwordHash")]
        public string PasswordHash { get; set; } = null!;  //hash pw save

        [BsonElement("role")]
        public string Role { get; set; } = "basic"; // default: basic => "vip"
    }
}
