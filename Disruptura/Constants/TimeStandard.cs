using System;
using System.Collections.Generic;
using System.Text;

namespace Disruptura.Constants {
    public enum Days {
        Dridas,
        Abri,

        Nocta,
        Sola,

    }
    public enum Months {
        Biscoito,
        Aaaa
    }

    internal static class TimeStandard {
        public const int MonthsInYear = 13;
        public const int DaysInMonth = DaysInWeek * 4;
        public const int DaysInWeek = 7;
        public const int HoursInDay = 20;
        public const int MinutesInHour = 100;
        public const int MinutesInDay = HoursInDay * MinutesInHour;
        public const int TurnInMinutes = 10;
        
    }
}
