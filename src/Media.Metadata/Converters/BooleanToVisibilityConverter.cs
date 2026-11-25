// -----------------------------------------------------------------------
// <copyright file="BooleanToVisibilityConverter.cs" company="RossKing">
// Copyright (c) RossKing. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace Media.Metadata.Converters;

/// <summary>
/// The <see cref="bool"/> to <see cref="Microsoft.UI.Xaml.Visibility"/> <see cref="Microsoft.UI.Xaml.Data.IValueConverter"/>.
/// </summary>
internal sealed partial class BooleanToVisibilityConverter : Microsoft.UI.Xaml.Data.IValueConverter
{
    /// <inheritdoc/>
    public object Convert(object value, Type targetType, object parameter, string language) => value is false ? Microsoft.UI.Xaml.Visibility.Collapsed : Microsoft.UI.Xaml.Visibility.Visible;

    /// <inheritdoc/>
    public object ConvertBack(object value, Type targetType, object parameter, string language) => value is Microsoft.UI.Xaml.Visibility.Visible;
}