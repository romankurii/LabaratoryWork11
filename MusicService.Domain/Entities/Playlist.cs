using System;
using System.Collections.Generic;
using System.Text;

namespace MusicService.Domain.Entities;

public class Playlist
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public List<Song> Songs { get; set; } = new List<Song>();
}
