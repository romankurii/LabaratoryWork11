using System;
using System.Collections.Generic;
using System.Text;

using MusicService.Domain.Entities;
using MusicService.Domain.Interfaces;

namespace MusicService.Application.Services;

public class SongService
{
    private readonly ISongRepository _songRepository;

    public SongService(ISongRepository songRepository)
    {
        _songRepository = songRepository;
    }

    public async Task<IEnumerable<Song>> GetSongsAsync()
        => await _songRepository.GetAllAsync();

    public async Task<Song?> GetSongByIdAsync(int id)
        => await _songRepository.GetByIdAsync(id);

    public async Task AddSongAsync(Song song)
        => await _songRepository.AddAsync(song);

    public async Task UpdateSongAsync(Song song)
        => await _songRepository.UpdateAsync(song);

    public async Task DeleteSongAsync(int id)
        => await _songRepository.DeleteAsync(id);
}
