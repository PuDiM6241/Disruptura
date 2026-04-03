using System;
using System.Collections.Generic;
using System.Text;

namespace Disruptura.Models {
    public enum TypeOfUsers {
        Player,
        GrandMaster
    }

    internal class User {
        public required string Id { get; set; }
        public TypeOfUsers UserType { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public List<Character>? Characters { get; set; } = new List<Character>();

    }

}
