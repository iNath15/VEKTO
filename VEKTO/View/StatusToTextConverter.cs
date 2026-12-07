using System.Globalization;
using System.Windows.Data;
using VEKTO.Model;

namespace VEKTO {
    public class StatusToTextConverter : IValueConverter {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) {
            return value switch
            {
                Status.Awaiting => "Afventer",
                Status.InProgress => "Aktiv",
                Status.Completed => "Afsluttet",
                Status.Closed => "Lukket",
                _ => value?.ToString() ?? ""
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) {
            throw new NotSupportedException();
        }
    }
}