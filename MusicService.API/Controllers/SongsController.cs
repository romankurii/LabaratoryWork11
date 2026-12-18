using Microsoft.AspNetCore.Mvc;
using MusicService.Application.Services;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace MusicService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SongsController : ControllerBase
{
    private readonly SongService _songService;

    public SongsController(SongService songService)
    {
        _songService = songService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
        => Ok(await _songService.GetSongsAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var song = await _songService.GetSongByIdAsync(id);

        return song == null ? NotFound() : Ok(song);
    }
}
