using Quizmon.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Quizmon.Domain.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationInDays { get; set; }

        public ICollection<Subscription>? Subscriptions { get; set; } = new List<Subscription>();
    }
}
