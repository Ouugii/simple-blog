using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace dotnetAPIBlog.Models
{
    public class Blog
    {
        [BsonId] // tương tự _id trong Mongoose
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("title")]
        public required string Title { get; set; }

        [BsonElement("content")]
        public required string Content { get; set; }

        [BsonElement("author")]
        public required string Author { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        //1 image
        [BsonElement("imageUrl")]
        public string? ImageUrl { get; set; }
    }
}
