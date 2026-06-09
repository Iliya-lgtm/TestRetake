using Microsoft.AspNetCore.Mvc;
using PracticeTest1.DTOs;
using PracticeTest1.Exceptions;
using PracticeTest1.Services;

namespace PracticeTest1.Controllers;

[ApiController]
[Route("api/artifacts")]
public class ArtifactsController : ControllerBase
{
    private readonly IDbService _dbService;

    public ArtifactsController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateArtifact([FromBody] CreateArtifactWithProjectDto dto)
    {
        try
        {
            var newProjectId = await _dbService.CreateArtifactWithProjectAsync(dto);
            return Created($"api/projects/{newProjectId}", new { projectId = newProjectId });
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (BadRequestException e)
        {
            return BadRequest(e.Message);
        }
    }
}
