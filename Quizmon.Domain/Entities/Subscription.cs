using System;
using System.Collections.Generic;
using System.Text;
using Quizmon.Domain.Enum;
using Quizmon.Domain.Common;

namespace Quizmon.Domain.Entities
{
    public class Subscription : BaseEntity
    {
        public Guid UserId { get; set; }
        public User? User { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public SubscriptionStatus Status { get; set; }
        public Guid PlanId { get; set; }
        public Plan? Plan { get; set; }
    }
}
