namespace Money_Counter;

public static class PayrollMath
{
    // Nazwy miesięcy w aktualnym języku aplikacji (patrz Loc.cs / LocStrings.cs).
    public static string[] MonthNames => Loc.MonthNames;

    // Wymiar czasu pracy dla standardowego pełnego etatu: 8 godzin,
    // od poniedziałku do piątku, z pomniejszeniem za święta przypadające
    // w każdy dzień poza niedzielą (w tym sobotę).
    public static int GetNominalMonthlyHours(int year, int month)
    {
        int hours = 0;
        int daysInMonth = DateTime.DaysInMonth(year, month);
        HashSet<DateTime> holidays = GetPolishHolidays(year);

        for (int day = 1; day <= daysInMonth; day++)
        {
            DateTime date = new DateTime(year, month, day);
            if (date.DayOfWeek >= DayOfWeek.Monday && date.DayOfWeek <= DayOfWeek.Friday)
                hours += 8;

            if (holidays.Contains(date.Date) && date.DayOfWeek != DayOfWeek.Sunday)
                hours -= 8;
        }

        return Math.Max(0, hours);
    }

    public static decimal CalculateNightPremium(decimal nightHours, decimal minimumMonthlyWage, int year, int month)
    {
        int nominalHours = GetNominalMonthlyHours(year, month);
        if (nominalHours <= 0 || nightHours <= 0 || minimumMonthlyWage <= 0)
            return 0m;

        decimal hourlyMinimumRate = minimumMonthlyWage / nominalHours;
        return nightHours * hourlyMinimumRate * 0.20m;
    }

    public static HashSet<DateTime> GetPolishHolidays(int year)
    {
        var holidays = new HashSet<DateTime>();

        void AddFixed(int month, int day) => holidays.Add(new DateTime(year, month, day));

        AddFixed(1, 1);   // Nowy Rok
        AddFixed(1, 6);   // Trzech Króli
        AddFixed(5, 1);   // Święto Pracy
        AddFixed(5, 3);   // Święto Konstytucji 3 Maja
        AddFixed(8, 15);  // Wniebowzięcie NMP / Święto Wojska Polskiego
        AddFixed(11, 1);  // Wszystkich Świętych
        AddFixed(11, 11); // Święto Niepodległości
        if (year >= 2025)
            AddFixed(12, 24); // Wigilia - dzień ustawowo wolny od 2025 r.
        AddFixed(12, 25);
        AddFixed(12, 26);

        DateTime easterSunday = CalculateEasterSunday(year);
        holidays.Add(easterSunday);
        holidays.Add(easterSunday.AddDays(1));   // Poniedziałek Wielkanocny
        holidays.Add(easterSunday.AddDays(49));  // Zielone Świątki
        holidays.Add(easterSunday.AddDays(60));  // Boże Ciało

        return holidays;
    }

    public static bool IsSundayOrHoliday(DateTime date, HashSet<DateTime> holidays)
    {
        return date.DayOfWeek == DayOfWeek.Sunday || holidays.Contains(date.Date);
    }

    public static bool TryParseDecimal(string? text, out decimal value)
    {
        // Najpierw normalizujemy polski przecinek do kropki i parsujemy bez
        // separatorów tysięcy, aby np. "32.50" nie zostało odczytane jako 3250.
        string normalized = (text ?? string.Empty).Trim().Replace(" ", string.Empty).Replace(',', '.');
        return decimal.TryParse(normalized,
            System.Globalization.NumberStyles.AllowLeadingSign | System.Globalization.NumberStyles.AllowDecimalPoint,
            System.Globalization.CultureInfo.InvariantCulture,
            out value);
    }


    private static DateTime CalculateEasterSunday(int year)
    {
        // Algorytm Meeusa/Jonesa/Butchera dla kalendarza gregoriańskiego.
        int a = year % 19;
        int b = year / 100;
        int c = year % 100;
        int d = b / 4;
        int e = b % 4;
        int f = (b + 8) / 25;
        int g = (b - f + 1) / 3;
        int h = (19 * a + b - d - g + 15) % 30;
        int i = c / 4;
        int k = c % 4;
        int l = (32 + 2 * e + 2 * i - h - k) % 7;
        int m = (a + 11 * h + 22 * l) / 451;
        int month = (h + l - 7 * m + 114) / 31;
        int day = ((h + l - 7 * m + 114) % 31) + 1;
        return new DateTime(year, month, day);
    }

    public static decimal CalculateNet(decimal grossSalary, decimal tax)
    {

        return grossSalary * (1 - tax / 100m);
    }
}