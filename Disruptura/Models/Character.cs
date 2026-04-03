using System;
using System.Collections.Generic;
using System.Text;
using Disruptura.Constants;

namespace Disruptura.Models {
    internal class Character {
        public required string Id { get; set; }
        public string? Name { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public Dictionary<Stats, Attribute> Status { get; set; } = new Dictionary<Stats, Attribute>();
        public Dictionary<Attributes, Attribute> Attributes { get; set; } = new Dictionary<Attributes, Attribute>();
    }
}
