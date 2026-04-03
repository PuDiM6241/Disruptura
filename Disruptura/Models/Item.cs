using System;
using System.Collections.Generic;
using System.Text;

namespace Disruptura.Models {
    internal abstract class Item {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Coin Value { get; set; }
        public int Volume { get; set; }
        public float Weight { get; set; }
        public int EnchantSlots { get; set; }
    }
}
