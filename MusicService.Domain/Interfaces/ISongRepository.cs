using MusicService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;



namespace MusicService.Domain.Interfaces;

public interface ISongRepository
{
    Task<IEnumerable<Song>> GetAllAsync();
    Task<Song?> GetByIdAsync(int id);
    Task AddAsync(Song song);
    Task UpdateAsync(Song song);
    Task DeleteAsync(int id);
}
