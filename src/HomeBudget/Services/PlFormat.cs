using System.Globalization;

namespace HomeBudget.Services;

public static class PlFormat
{
    private static readonly CultureInfo Pl = CultureInfo.GetCultureInfo("pl-PL");

    public static readonly string[] Months =
    {
        "Styczeń", "Luty", "Marzec", "Kwiecień", "Maj", "Czerwiec",
        "Lipiec", "Sierpień", "Wrzesień", "Październik", "Listopad", "Grudzień"
    };

    public static string MonthName(int month) => Months[Math.Clamp(month, 1, 12) - 1];

    public static string MonthYear(int year, int month) => $"{MonthName(month)} {year}";

    public static string Money(decimal value) => value.ToString("N2", Pl) + " zł";
}
