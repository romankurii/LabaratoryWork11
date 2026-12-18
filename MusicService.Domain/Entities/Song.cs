using System;
using System.Collections.Generic;
using System.Text;

namespace MusicService.Domain.Entities;

public class Song
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Duration { get; set; }
    public string Genre { get; set; } = string.Empty;

    public int ArtistId { get; set; }
    public Artist Artist { get; set; } = null!;

    public List<Playlist> Playlists { get; set; } = new List<Playlist>();
}
