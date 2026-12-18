using System;
using System.Collections.Generic;
using System.Text;

namespace MusicService.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsPremium { get; set; }

    public List<Playlist> Playlists { get; set; } = new List<Playlist>();
}
