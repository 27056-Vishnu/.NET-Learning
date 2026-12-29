using ItemManagement.Models.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ItemManagement.Models.Domain
{
    public class WorkItem
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)] // Stores Bson ObjectId as string in the database
        public string Id { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int Priority { get; set; }

        public DateTime DueDate { get; set; }

        public WorkItemStatus Status { get; set; }
    }
}

