using System.Globalization;

namespace DentalCare.Mobile.Converters
{
    public class StatusToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string status = value?.ToString() ?? "";
            string? param = parameter?.ToString();

            if (param == "Zauzet")
                return status == "Zauzet";

            return status == "Slobodan";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}