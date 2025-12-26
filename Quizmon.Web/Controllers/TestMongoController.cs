using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Quizmon.Domain.Entities.Mongo;
using Quizmon.Persistence.DatabaseContext;

namespace Quizmon.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestMongoController : ControllerBase
    {
        private readonly QuizmonMongoDbContext _mongoContext;

        public TestMongoController(QuizmonMongoDbContext mongoContext)
        {
            _mongoContext = mongoContext;
        }

        [HttpPost]
        public async Task<IActionResult> CreateDummyContent()
        {
            var content = new QuizContent
            {
                SqlQuizId = 1,
                Questions = new List<Question>
                {
                    new Question { Text = "MongoDB có phải SQL không?", Options = new List<AnswerOption>
                        {
                            new AnswerOption { Text = "Có", IsCorrect = false },
                            new AnswerOption { Text = "Không", IsCorrect = true }
                        }
                    }
                }
            };

            await _mongoContext.QuizContents.InsertOneAsync(content);
            return Ok(new { MongoId = content.Id, Message = "Đã lưu vào MongoDB!" });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _mongoContext.QuizContents.Find(_ => true).ToListAsync();
            return Ok(data);
        }
    }
}