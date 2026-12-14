using System.Globalization;

namespace MotoZona.Web.Helpers
{
    // Помощни методи за показване на цени и дати по български
    public static class Format
    {
        private static readonly CultureInfo bg = new CultureInfo("bg-BG");

        public static string Price(decimal price)
        {
            return price.ToString("N0", bg) + " €";
        }

        public static string Km(int km)
        {
            return km.ToString("N0", bg) + " км";
        }

        public static string Date(DateTime date)
        {
            return date.ToString("dd.MM.yyyy");
        }

        public static string DateTime(DateTime date)
        {
            return date.ToString("dd.MM.yyyy HH:mm");
        }
    }
}
