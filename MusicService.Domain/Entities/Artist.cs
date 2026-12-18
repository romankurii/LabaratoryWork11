using System;
using System.Collections.Generic;
using System.Text;

namespace MusicService.Domain.Entities;

public class Artist
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;

    public List<Song> Songs { get; set; } = new List<Song>();
}
