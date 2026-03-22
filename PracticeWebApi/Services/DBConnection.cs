using MongoDB.Driver;
using PracticeWebApi.Models;

namespace PracticeWebApi.Services
{
    public class DBConnection
    {
        public static readonly string connectionString = "mongodb://admin:password@localhost:27017/";
      

        public void GetEmployee()
        {
            // Create a client
            var client = new MongoClient(connectionString);

            // Get Database
            var database = client.GetDatabase("mydatabase");

            // Get Collections
            var collection = database.GetCollection<MyTable>("mytable");

            var data = collection.Find(x => x.id == "2");

        }
    }
}
