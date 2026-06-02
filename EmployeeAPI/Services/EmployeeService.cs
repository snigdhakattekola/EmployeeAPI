using EmployeeAPI.Models;
using MongoDB.Driver;

namespace EmployeeAPI.Services
{
    public class EmployeeService
    {
        private readonly IMongoCollection<Employee> _employees;
        private readonly IMongoCollection<User> _user;  
        public EmployeeService()
        {
            var client = new MongoClient("mongodb://localhost:27017");
            var database = client.GetDatabase("EmployeeDB");
            _employees = database.GetCollection<Employee>("Employees");
            _user = database.GetCollection<User>("user");
        }
        public List<Employee> Get() => _employees.Find(emp => true).ToList();

        public Employee Get(string empId) => _employees.Find(emp => emp.EmpId == empId).FirstOrDefault();
        public Employee Create(Employee emp)
        {
            _employees.InsertOne(emp);
            return emp;
        }

        public void Update(string empId, Employee empIn)
        {
            var existingEmployee =
                _employees.Find(e => e.EmpId == empId).FirstOrDefault();

            if (existingEmployee == null)
                throw new Exception("Employee not found");

            // ✅ Preserve MongoDB ObjectId
            empIn.Id = existingEmployee.Id;

            _employees.ReplaceOne(e => e.EmpId == empId, empIn);
        }

        public void Remove(string empId) => _employees.DeleteOne(emp => emp.EmpId == empId);
    }
}
