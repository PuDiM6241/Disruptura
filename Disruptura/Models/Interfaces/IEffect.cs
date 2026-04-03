using System;
using System.Collections.Generic;
using System.Text;

namespace Disruptura.Models.Interfaces {
    internal interface IEffect {
        bool IsActive { get; }
        bool IsExpired { get; }
        bool IsPermanent { get; }
        (float Value, float Percentage) TurnValueModifier { get; }

        void PassTime(float minutes);
        public (float Value, float Percentage) Simulate(float minutesToPass);
    }
}
