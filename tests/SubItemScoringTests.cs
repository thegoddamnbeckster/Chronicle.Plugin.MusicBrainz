using Chronicle.Plugins.Models;
using Xunit;

namespace Chronicle.Plugin.MusicBrainz.Tests;

public class SubItemScoringTests
{
    [Fact]
    public void AMultiDiscRelease_WhoseDiscsEachStartAtTrackOne_IsScoredNotThrown()
    {
        // Two discs, both numbered from 1: the track number repeats.
        var tracks = new List<(int TrackNumber, string Title, int? DurationMs)>
        {
            (1, "Disc one opener", 200_000), (2, "Disc one closer", 180_000),
            (1, "Disc two opener", 240_000), (2, "Disc two closer", 210_000),
        };
        var local = new List<SiblingInfo> { new("Disc one opener", ItemNumber: 1, DurationSeconds: 200) };

        var score = MusicBrainzMetadataProvider.ScoreSubItemMetadata(tracks, local);

        Assert.Equal(20, score); // the number matches, and so does the first disc's duration
    }
}
