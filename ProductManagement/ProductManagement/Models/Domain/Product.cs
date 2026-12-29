using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

public class Product
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [Required(ErrorMessage = "Product name is required")]
    [MaxLength(200)]
    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Part number is required")]
    [BsonElement("partNumber")]
    public string PartNumber { get; set; } = string.Empty;

    [BsonElement("family")]
    public string? Family { get; set; }

    [BsonElement("keywords")]
    public List<string> Keywords { get; set; } = new();

    [BsonElement("properties")]
    public Dictionary<string, string> Properties { get; set; } = new();

    [BsonElement("workspace")]
    public string? Workspace { get; set; }

    [BsonElement("createdAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}