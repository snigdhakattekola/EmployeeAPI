using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EmployeeAPI.Models
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string EmpId { get; set; }
        public string EmpName { get; set; }
        public string Password { get; set; }
        public string Role {  get; set; }
    }
}
