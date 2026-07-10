using EgyptHeritage.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Domain.Entites
{
    public class Category : EntityBase
    {
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;

        public ICollection<Place> Places { get; set; } = new List<Place>();
    }
}
