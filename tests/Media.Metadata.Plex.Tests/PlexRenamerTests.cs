// -----------------------------------------------------------------------
// <copyright file="PlexRenamerTests.cs" company="RossKing">
// Copyright (c) RossKing. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace Media.Metadata.Plex.Tests;

using System;
using System.Collections.Generic;
using System.Text;

public class PlexRenamerTests
{
    private const string Extension = ".mp4";

    private const string Current = $"Dummy{Extension}";

    private readonly PlexRenamer renamer = new();

    [Test]
    public async Task ThrowsWithNoName()
    {
        await Assert.That(() => this.renamer.GetFileName(Current, new TestMovie(null!))).Throws<InvalidOperationException>();
    }

    [Test]
    public async Task ThrowsWithNoReleaseYear()
    {
        await Assert.That(() => this.renamer.GetFileName(Current, new TestMovie("Batman"))).Throws<InvalidOperationException>();
    }

    [Test]
    public async Task ThrowsWithNoShow()
    {
        await Assert.That(() => this.renamer.GetFileName(Current, new TestEpisode("Pilot") { Season = 1, Number = 1 })).Throws<InvalidOperationException>();
    }

    [Test]
    public async Task ThrowsWithNoSeason()
    {
        await Assert.That(() => this.renamer.GetFileName(Current, new TestEpisode("Pilot") { Show = "The Show", Number = 1 })).Throws<InvalidOperationException>();
    }

    [Test]
    public async Task ThrowsWithNoNumber()
    {
        await Assert.That(() => this.renamer.GetFileName(Current, new TestEpisode("Pilot") { Show = "The Show", Season = 1 })).Throws<InvalidOperationException>();
    }

    [Test]
    [MethodDataSource(nameof(GetMovies))]
    public async Task RenameMovie(Movie video, string expected)
    {
        await Assert.That(this.renamer.GetFileName(Current, video)).IsEqualTo(expected);
    }

    [Test]
    [MethodDataSource(nameof(GetEpisodes))]
    public async Task RenameEpisode(Episode video, string expected)
    {
        await Assert.That(this.renamer.GetFileName(Current, video)).IsEqualTo(expected);
    }
 
    public static IEnumerable<Func<(Movie, string)>> GetMovies()
    {
        // Basic: a single movie in its own folder (Plex's recommended layout).
        yield return () => (new TestMovie("Batman") { Release = new DateTime(1989, 6, 23) }, Path.Join("Movies", "Batman (1989)", $"Batman (1989){Extension}"));

        // Multiple editions: each edition gets its own folder, and the {edition-...} suffix is applied to both the folder and the file.
        yield return () => (new TestMovie("Blade Runner") { Release = new DateTime(1982, 6, 25), Edition = "Director's Cut" }, Path.Join("Movies", "Blade Runner (1982) {edition-Director's Cut}", $"Blade Runner (1982) {{edition-Director's Cut}}{Extension}"));
        yield return () => (new TestMovie("Blade Runner") { Release = new DateTime(1982, 6, 25), Edition = "Final Cut" }, Path.Join("Movies", "Blade Runner (1982) {edition-Final Cut}", $"Blade Runner (1982) {{edition-Final Cut}}{Extension}"));

        // Multiple parts: the split parts share the movie's folder, with the part name appended to the file only.
        yield return () => (new TestMovie("The Lord of the Rings") { Release = new DateTime(2001, 12, 18), Work = "part 1" }, Path.Join("Movies", "The Lord of the Rings (2001)", $"The Lord of the Rings (2001) - part 1{Extension}"));

        // Sanitisation: characters that are invalid in file/folder names (e.g. ':') are replaced in both the folder and the file.
        yield return () => (new TestMovie("Star Wars: The Force Awakens") { Release = new DateTime(2015, 12, 17) }, Path.Join("Movies", "Star Wars_ The Force Awakens (2015)", $"Star Wars_ The Force Awakens (2015){Extension}"));
    }

    public static IEnumerable<Func<(Episode, string)>> GetEpisodes()
    {
        // Standard, season-based episode (Plex: ShowName - sXXeYY - Optional_Info).
        yield return () => (new TestEpisode("An Unearthly Child") { Show = "Doctor Who", Season = 1, Number = 1 }, Path.Join("TV Shows", "Doctor Who", "Season 01", $"Doctor Who - s01e01 - An Unearthly Child{Extension}"));

        // Television special: season zero (Plex: specials live in "Season 00", s00eXX).
        yield return () => (new TestEpisode("Straight to the Heart") { Show = "Grey's Anatomy", Season = 0, Number = 1 }, Path.Join("TV Shows", "Grey's Anatomy", "Season 00", $"Grey's Anatomy - s00e01 - Straight to the Heart{Extension}"));

        // Episode split across multiple files (Plex: Split_Name, e.g. partX).
        yield return () => (new TestEpisode(null!) { Show = "Grey's Anatomy", Season = 1, Number = 1, Part = 1 }, Path.Join("TV Shows", "Grey's Anatomy", "Season 01", $"Grey's Anatomy - s01e01 - part1{Extension}"));

        // Episode with no name.
        yield return () => (new TestEpisode(null!) { Show = "Grey's Anatomy", Season = 1, Number = 3 }, Path.Join("TV Shows", "Grey's Anatomy", "Season 01", $"Grey's Anatomy - s01e03{Extension}"));

        // Episode with additional optional info (Work) appended after the episode name.
        yield return () => (new TestEpisode("Elijah Wood") { Show = "The Colbert Report", Season = 8, Number = 1, Work = "bonus" }, Path.Join("TV Shows", "The Colbert Report", "Season 08", $"The Colbert Report - s08e01 - Elijah Wood - bonus{Extension}"));

        // Sanitisation: characters invalid in file/folder names (e.g. ':') are replaced in both the folder and the file.
        yield return () => (new TestEpisode("Cargo") { Show = "Star Wars: The Clone Wars", Season = 1, Number = 1 }, Path.Join("TV Shows", "Star Wars_ The Clone Wars", "Season 01", $"Star Wars_ The Clone Wars - s01e01 - Cargo{Extension}"));
    }

    private sealed record TestMovie(string Name) : Movie(Name, null, null, null, null, null, null, null, null)
    {
        public override string ToString() => this.Name ?? "null";
    }

    private sealed record TestEpisode(string Name) : Episode(Name, null, null, null, null, null, null, null, null)
    {
        public override string ToString() => $"{this.Show ?? "null"} - {this.Name ?? "null"}";
    }
}