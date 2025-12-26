using System;
using System.Collections.Generic;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Quizmon.Domain.Entities.Mongo
{
    public class QuizContent
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;
        public int SqlQuizId { get; set; }
        public List<Question> Questions { get; set; } = new();
    }

    public class Question
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Type { get; set; } = "MULTIPLE_CHOICE";
        public string Text { get; set; } = null!;
        public int TimeLimitSeconds { get; set; } = 20;
        public int Points { get; set; } = 1000;
        public List<AnswerOption> Options { get; set; } = new();
    }

    public class AnswerOption
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Text { get; set; } = null!;
        public bool IsCorrect { get; set; } = false;
    }
}
