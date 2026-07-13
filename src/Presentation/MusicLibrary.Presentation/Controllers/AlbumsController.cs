using Microsoft.AspNetCore.Mvc;
using MusicLibrary.Application.Models.AlbumModels.Dtos;
using MusicLibrary.Application.Models.AlbumModels.Interfaces;

namespace MusicLibrary.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlbumsController : ControllerBase
{
    private readonly IAlbumService _albumService;

    public AlbumsController(IAlbumService albumService)
    {
        _albumService = albumService;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_albumService.GetAll());

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id) => Ok(_albumService.GetById(id));

    [HttpPost]
    public IActionResult Add([FromBody] CreateAlbumDto dto) => Ok(_albumService.Add(dto));

    [HttpPut]
    public IActionResult Update([FromBody] AlbumDto dto) => Ok(_albumService.Update(dto));

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        _albumService.Delete(id);
        return NoContent();
    }

    [HttpGet("by-artist/{artistId:int}")]
    public IActionResult GetAlbumsByArtistWithTracks(int artistId) => Ok(_albumService.GetAlbumsByArtistWithTracks(artistId));
}
