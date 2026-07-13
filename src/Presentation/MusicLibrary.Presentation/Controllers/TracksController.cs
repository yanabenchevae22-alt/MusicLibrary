using Microsoft.AspNetCore.Mvc;
using MusicLibrary.Application.Models.TrackModels.Dtos;
using MusicLibrary.Application.Models.TrackModels.Interfaces;

namespace MusicLibrary.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TracksController : ControllerBase
{
    private readonly ITrackService _trackService;

    public TracksController(ITrackService trackService)
    {
        _trackService = trackService;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_trackService.GetAll());

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id) => Ok(_trackService.GetById(id));

    [HttpPost]
    public IActionResult Add([FromBody] CreateTrackDto dto) => Ok(_trackService.Add(dto));

    [HttpPut]
    public IActionResult Update([FromBody] TrackDto dto) => Ok(_trackService.Update(dto));

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        _trackService.Delete(id);
        return NoContent();
    }

    [HttpGet("by-genre/{genre}")]
    public IActionResult GetTracksByGenreAcrossAlbums(string genre) => Ok(_trackService.GetTracksByGenreAcrossAlbums(genre));
}
