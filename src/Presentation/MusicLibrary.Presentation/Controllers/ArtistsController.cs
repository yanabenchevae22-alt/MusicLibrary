using Microsoft.AspNetCore.Mvc;
using MusicLibrary.Application.Models.ArtistModels.Dtos;
using MusicLibrary.Application.Models.ArtistModels.Interfaces;

namespace MusicLibrary.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArtistsController : ControllerBase
{
    private readonly IArtistService _artistService;

    public ArtistsController(IArtistService artistService)
    {
        _artistService = artistService;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_artistService.GetAll());

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id) => Ok(_artistService.GetById(id));

    [HttpPost]
    public IActionResult Add([FromBody] CreateArtistDto dto) => Ok(_artistService.Add(dto));

    [HttpPut]
    public IActionResult Update([FromBody] ArtistDto dto) => Ok(_artistService.Update(dto));

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        _artistService.Delete(id);
        return NoContent();
    }
}
