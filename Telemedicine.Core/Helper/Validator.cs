using System.Globalization;

namespace Telemedicine.Core.Helper
{
    public static class Validator
    {
        public static bool IsBirthdayValid(string date)
        {

            return DateTime.TryParseExact(
                date,
                "yyyy/MM/dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None, out _);

        }


    }
}
