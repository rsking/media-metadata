// -----------------------------------------------------------------------
// <copyright file="ColorDifference.cs" company="RossKing">
// Copyright (c) RossKing. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace Media.Metadata;

/// <summary>
/// Represents a color difference.
/// </summary>
public sealed class ColorDifference : IEquatable<ColorDifference>
{
    /// <summary>
    /// Initialises a new instance of the <see cref="ColorDifference"/> class.
    /// </summary>
    public ColorDifference()
    {
        this.Alpha = byte.MaxValue;
        this.Red = 0;
        this.Green = 0;
        this.Blue = 0;
    }

    /// <summary>
    /// Initialises a new instance of the <see cref="ColorDifference"/> class.
    /// </summary>
    /// <param name="rgbTolerance">The tolerance.</param>
    public ColorDifference(byte rgbTolerance)
    {
        this.Alpha = byte.MaxValue;
        this.Red = rgbTolerance;
        this.Green = rgbTolerance;
        this.Blue = rgbTolerance;
    }

    /// <summary>
    /// Initialises a new instance of the <see cref="ColorDifference"/> class.
    /// </summary>
    /// <param name="red">The red tolerance.</param>
    /// <param name="green">The green tolerance.</param>
    /// <param name="blue">The blue tolerance.</param>
    public ColorDifference(byte red, byte green, byte blue)
    {
        this.Alpha = byte.MaxValue;
        this.Red = red;
        this.Green = green;
        this.Blue = blue;
    }

    /// <summary>
    /// Initialises a new instance of the <see cref="ColorDifference"/> class.
    /// </summary>
    /// <param name="alpha">The alpah tolerance.</param>
    /// <param name="red">The red tolerance.</param>
    /// <param name="green">The green tolerance.</param>
    /// <param name="blue">The blue tolerance.</param>
    public ColorDifference(byte alpha, byte red, byte green, byte blue)
    {
        this.Alpha = alpha;
        this.Red = red;
        this.Green = green;
        this.Blue = blue;
    }

    /// <summary>
    /// Initialises a new instance of the <see cref="ColorDifference"/> class.
    /// </summary>
    /// <param name="color">The color.</param>
    public ColorDifference(Color color)
    {
        var rgba = color.ToPixel<SixLabors.ImageSharp.PixelFormats.Rgba32>();
        this.Red = rgba.R;
        this.Green = rgba.G;
        this.Blue = rgba.B;
        this.Alpha = rgba.A;
    }

    /// <summary>
    /// Gets or sets the alpha.
    /// </summary>
    public byte Alpha { get; set; }

    /// <summary>
    /// Gets or sets the red.
    /// </summary>
    public byte Red { get; set; }

    /// <summary>
    /// Gets or sets the green.
    /// </summary>
    public byte Green { get; set; }

    /// <summary>
    /// Gets or sets the blue.
    /// </summary>
    public byte Blue { get; set; }

    /// <summary>
    /// Implements not-equals.
    /// </summary>
    /// <param name="left">The lhs.</param>
    /// <param name="right">The rhs.</param>
    /// <returns>The result.</returns>
    public static bool operator !=(ColorDifference left, ColorDifference right) => !(left == right);

    /// <summary>
    /// Implements equals.
    /// </summary>
    /// <param name="left">The lhs.</param>
    /// <param name="right">The rhs.</param>
    /// <returns>The result.</returns>
    public static bool operator ==(ColorDifference left, ColorDifference right) => left is { } l && l.Equals(right);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is ColorDifference colorDifference && this.Equals(colorDifference);

    /// <inheritdoc/>
    public bool Equals(ColorDifference? other)
    {
        if (other is null)
        {
            return false;
        }

        return ReferenceEquals(this, other) || (this.Alpha == other.Alpha && this.Red == other.Red && this.Green == other.Green && this.Blue == other.Blue);
    }

    /// <inheritdoc/>
    public override string ToString() => string.Format(System.Globalization.CultureInfo.CurrentCulture, Properties.Resources.ColorDifferenceToString, this.Alpha, this.Red, this.Green, this.Blue);

    /// <inheritdoc/>
    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(this.ToString());

    /// <summary>
    /// Tests whether this instance meets tolerance.
    /// </summary>
    /// <param name="tolerance">The tolerance.</param>
    /// <returns>The results.</returns>
    internal bool MeetsTolerance(ColorDifference tolerance) => this.Alpha <= tolerance.Alpha && this.Red <= tolerance.Red && this.Green <= tolerance.Green && this.Blue <= tolerance.Blue;

    /// <summary>
    /// Calculates the margin.
    /// </summary>
    /// <param name="tolerance">The tolerance.</param>
    /// <returns>The margin.</returns>
    internal Color CalculateMargin(ColorDifference tolerance) => Color.FromRgba((byte)Math.Abs(this.Red - tolerance.Red), (byte)Math.Abs(this.Green - tolerance.Green), (byte)Math.Abs(this.Blue - tolerance.Blue), (byte)Math.Abs(this.Alpha - tolerance.Alpha));
}