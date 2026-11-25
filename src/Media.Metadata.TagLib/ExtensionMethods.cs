// -----------------------------------------------------------------------
// <copyright file="ExtensionMethods.cs" company="RossKing">
// Copyright (c) RossKing. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace Media.Metadata;

/// <summary>
/// The extension methods.
/// </summary>
public static class ExtensionMethods
{
    /// <summary>
    /// Gets the chapters from the file.
    /// </summary>
    /// <param name="info">The file information.</param>
    /// <returns>The chapter information.</returns>
    /// <exception cref="InvalidOperationException">No chapters could be extracted.</exception>
    public static IEnumerable<MediaChapter> GetChapters(this FileInfo info)
    {
        using var stream = info.OpenRead();
        var extractor = new Tracks.ChapterExtractor(stream);
        extractor.Run();

        if (extractor.Chapters is { } chapters)
        {
            return chapters.Select(static chap => new MediaChapter(chap.Name, chap.Time));
        }

        // create a single chapter for the full length from the video track
        if (extractor.Tracks is { } tracks
            && Array.Find(tracks, static t => string.Equals(t.Type, "vide", StringComparison.Ordinal)) is { Type: "vide" } videoTrack)
        {
            var duration = (videoTrack.Duration ?? 0D) / (videoTrack.TimeUnitPerSecond ?? 1D);
            return Create(new MediaChapter("Chapter 1", TimeSpan.FromSeconds(duration)));

            static IEnumerable<T> Create<T>(T value)
            {
                yield return value;
            }
        }

        throw new InvalidOperationException();
    }

    /// <summary>
    /// Gets the tracks from the file.
    /// </summary>
    /// <param name="info">The file information.</param>
    /// <returns>The track information.</returns>
    public static IEnumerable<MediaTrack> GetTracks(this FileInfo info)
    {
        using var stream = info.OpenRead();
        var extractor = new Tracks.ChapterExtractor(stream);
        extractor.Run();

        if (extractor.Tracks is { } tracks)
        {
            return tracks.Select(MediaTrack);

            static MediaTrack MediaTrack(Tracks.TrakInfo trackInfo)
            {
                return new(
                    (int)(trackInfo.Id ?? 0),
                    GetTrackType(trackInfo.Type),
                    trackInfo.Language);

                static MediaTrackType GetTrackType(string? type)
                {
                    return type switch
                    {
                        "vide" => MediaTrackType.Video,
                        "soun" => MediaTrackType.Audio,
                        "text" => MediaTrackType.Text,
                        _ => MediaTrackType.Unknown,
                    };
                }
            }
        }

        return [];
    }
}