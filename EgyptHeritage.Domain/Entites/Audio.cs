using EgyptHeritage.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Domain.Entites
{
    public class Audio : EntityBase
    {
        public Guid PlaceId { get; set; }
        public string AudioUrlAr { get; set; } = string.Empty;
        public string AudioUrlEn { get; set; } = string.Empty;
        public string ScriptAr { get; set; } = string.Empty;
        public string ScriptEn { get; set; } = string.Empty;
        public string Script { get; set; } = string.Empty;
        public Place Place { get; set; } = null!;
    }
}
