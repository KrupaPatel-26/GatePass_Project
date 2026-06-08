using GatePass.Models;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GatePass.Services
{
    public class MongoDbService
    {
        private readonly IMongoCollection<Visitor> _visitorCollection;
        private readonly IMongoCollection<NewEmployee> _employeeCollection;

        public MongoDbService(IConfiguration config)
        {
            var client = new MongoClient(config["ConnectionStrings:MongoDb"]);
            var database = client.GetDatabase(config["DatabaseName"]);
            _visitorCollection = database.GetCollection<Visitor>("Visitors");
            _employeeCollection = database.GetCollection<NewEmployee>("Employees");
        }

        #region Visitor Methods

        public async Task<List<Visitor>> GetAllVisitorsAsync() =>
            await _visitorCollection.Find(_ => true).ToListAsync();

        public async Task AddVisitorAsync(Visitor visitor) =>
            await _visitorCollection.InsertOneAsync(visitor);

        public async Task<Visitor> GetVisitorByIdAsync(string id) =>
            await _visitorCollection.Find(v => v.Id == id).FirstOrDefaultAsync();

        public async Task<bool> UpdateVisitorAsync(Visitor visitor)
        {
            if (string.IsNullOrEmpty(visitor.Id))
            {
                Console.WriteLine("Update failed: visitor.Id is null or empty.");
                return false;
            }

            var result = await _visitorCollection.ReplaceOneAsync(v => v.Id == visitor.Id, visitor, new ReplaceOptions { IsUpsert = false });
            Console.WriteLine($"MatchedCount: {result.MatchedCount}, ModifiedCount: {result.ModifiedCount}");
            return result.ModifiedCount > 0;
        }

        #endregion

        #region Employee Methods

        public async Task<List<NewEmployee>> GetAllEmployeesAsync() =>
            await _employeeCollection.Find(_ => true).ToListAsync();

        public async Task AddEmployeeBadgeRequestAsync(NewEmployee employee) =>
            await _employeeCollection.InsertOneAsync(employee);

        public async Task<NewEmployee> GetEmployeeByIdAsync(string id) =>
            await _employeeCollection.Find(e => e.Id == id).FirstOrDefaultAsync();

        public async Task<bool> UpdateEmployeeAsync(NewEmployee employee)
        {
            // Ensure employee.Id is not null or empty
            if (string.IsNullOrEmpty(employee.Id))
            {
                Console.WriteLine("Update failed: employee.Id is null or empty.");
                return false;
            }

            // Create a filter based on the employee Id
            var filter = Builders<NewEmployee>.Filter.Eq(e => e.Id, employee.Id);

            // Perform the update; set upsert to false unless you want to insert if not found
            var result = await _employeeCollection.ReplaceOneAsync(
                filter,
                employee,
                new ReplaceOptions { IsUpsert = false }
            );

            Console.WriteLine($"MatchedCount: {result.MatchedCount}, ModifiedCount: {result.ModifiedCount}");

            // Return true if a document was actually modified
            return result.ModifiedCount > 0;
        }


        #endregion
    }
}
