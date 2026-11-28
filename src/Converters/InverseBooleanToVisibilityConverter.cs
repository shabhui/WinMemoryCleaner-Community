using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace WinMemoryCleaner
{
    /// <summary>
    /// Represents the converter that converts Boolean values to and from <see cref="T:System.Windows.Visibility" /> enumeration values.
    /// </summary>
    /// <seealso cref="IValueConverter" />
    [ValueConversion(typeof(bool), typeof(Visibility))]
    public sealed class InverseBooleanToVisibilityConverter : IValueConverter
    {
        private static readonly object VisibleBox = Visibility.Visible;
        private static readonly object CollapsedBox = Visibility.Collapsed;
        private static readonly object TrueBox = true;
        private static readonly object FalseBox = false;

        /// <summary>
        /// Converts a negation Boolean value to a <see cref="T:System.Windows.Visibility" /> enumeration value
        /// </summary>
        /// <param name="value">The value produced by the binding source.</param>
        /// <param name="targetType">The type of the binding target property.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        /// <returns>
        /// A converted value. If the method returns null, the valid null value is used.
        /// </returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var flag = value is bool && (bool)value;
            return flag ? CollapsedBox : VisibleBox;
        }

        /// <summary>
        /// Converts a <see cref="T:System.Windows.Visibility" /> enumeration value to a negation Boolean value.
        /// </summary>
        /// <param name="value">The value that is produced by the binding target.</param>
        /// <param name="targetType">The type to convert to.</param>
        /// <param name="parameter">The converter parameter to use.</param>
        /// <param name="culture">The culture to use in the converter.</param>
        /// <returns>
        /// A converted value. If the method returns null, the valid null value is used.
        /// </returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is Visibility && (Visibility)value == Visibility.Visible) ? FalseBox : TrueBox;
        }
    }
}
