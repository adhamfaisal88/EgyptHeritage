using EgyptHeritage.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Domain.Entites
{
    public class VisitLog : EntityBase
    {
        public Guid UserId { get; set; }
        public Guid PlaceId { get; set; }
        public DateTime VisitedAt { get; set; } = DateTime.UtcNow;
        public Place Place { get; set; } = null!;
    }
}
