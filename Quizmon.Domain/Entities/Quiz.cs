using Quizmon.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Quizmon.Domain.Entities
{
    public class Quiz : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string MongoQuizId { get; set; } = string.Empty;
        public Boolean IsPublic { get; set; }

        public Guid UserId { get; set; }
        public User? User { get; set; }
    }
}
