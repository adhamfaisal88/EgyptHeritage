using EgyptHeritage.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Domain.Entites
{
    public class Review : EntityBase
    {
        public Guid UserId { get; set; }
        public Guid PlaceId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public Place Place { get; set; } = null!;
    }
}
