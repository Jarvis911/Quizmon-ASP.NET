using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using Quizmon.Domain.Entities.Mongo;
using System;
using System.Collections.Generic;
using System.Text;

namespace Quizmon.Persistence.DatabaseContext
{
    public class QuizmonMongoDbContext
    {
        private readonly IMongoDatabase _database;

        public QuizmonMongoDbContext(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MongoDbConnection");
            var databaseName = configuration.GetSection("MongoDbSettings:DatabaseName").Value;

            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<QuizContent> QuizContents =>
            _database.GetCollection<QuizContent>("quiz_contents");
    }
}
