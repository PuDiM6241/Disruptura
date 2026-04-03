using System;
using System.Collections.Generic;
using System.Text;

namespace Disruptura.Models.Interfaces {
    internal interface IIdentity {
        string? Id { get; } //Vem do DB.
        string Name { get; }
        string Description { get; }
        IIdentity? Source { get; }
    }
}
