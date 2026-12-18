using System;
using System.Collections.Generic;
using System.Text;
using MusicService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using MusicService.Domain.Entities;
using MusicService.Infrastructure.Data;

namespace MusicService.Infrastructure.Repositories;

public class SongRepository : ISongRepository
{
    private readonly AppDbContext _context;

    public SongRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Song>> GetAllAsync()
    {
        return await _context.Songs.ToListAsync();
    }

    public async Task<Song?> GetByIdAsync(int id)
    {
        return await _context.Songs.FindAsync(id);
    }

    public async Task AddAsync(Song song)
    {
        _context.Songs.Add(song);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Song song)
    {
        _context.Songs.Update(song);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var song = await _context.Songs.FindAsync(id);

        if (song != null)
        {
            _context.Songs.Remove(song);
            await _context.SaveChangesAsync();
        }
    }
}
