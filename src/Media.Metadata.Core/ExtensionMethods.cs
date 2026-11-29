// -----------------------------------------------------------------------
// <copyright file="ExtensionMethods.cs" company="RossKing">
// Copyright (c) RossKing. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace Media.Metadata;

using System.Reflection;

/// <summary>
/// The extension methods.
/// </summary>
internal static class ExtensionMethods
{
    /// <summary>
    /// Gets the image asynchronously.
    /// </summary>
    /// <param name="remoteVideo">The remote video.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The image.</returns>
    public static async ValueTask<(Image Image, SixLabors.ImageSharp.Formats.IImageFormat ImageFormat)> DownloadImageAsync(this IRemoteImage remoteVideo, CancellationToken cancellationToken = default)
    {
        if (remoteVideo.ImageUri is { } imageUri)
        {
            using var stream = new MemoryStream();
            using (var client = new HttpClient())
            {
                var networkStream = await client.GetStreamAsync(imageUri, cancellationToken).ConfigureAwait(false);
                await using (networkStream.ConfigureAwait(false))
                {
                    await networkStream.CopyToAsync(stream, cancellationToken).ConfigureAwait(false);
                }
            }

            stream.Position = 0;
            var format = await Image.DetectFormatAsync(stream, cancellationToken).ConfigureAwait(false);

            stream.Position = 0;
            var image = await Image.LoadAsync(stream, cancellationToken).ConfigureAwait(false);

            return (image, format);
        }

        return default;
    }

    /// <summary>
    /// Gets the file name.
    /// </summary>
    /// <param name="renamer">The file name.</param>
    /// <param name="localVideo">The local video.</param>
    /// <returns>The renamed file name.</returns>
    public static string? GetFileName(this IRenamer renamer, LocalVideo localVideo) => renamer.GetFileName(localVideo.FileInfo.FullName, localVideo);
}