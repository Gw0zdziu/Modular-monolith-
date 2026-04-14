using Confab.Modules.Conferences.Core.DTO;
using Confab.Modules.Conferences.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace Confab.Modules.Conferences.Api.Controllers;

internal class ConferencesController : BaseController
{
    private readonly IConferenceService _conferenceService;

    public ConferencesController(IConferenceService conferenceService)
    {
        _conferenceService = conferenceService;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ConferenceDetailsDto>> Get([FromRoute]Guid id)
    {
        return OkOrNotFound(await _conferenceService.GetAsync(id));
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ConferenceDto>>> BrowseAsync()
    {
        return Ok(await _conferenceService.BrowseAsync());
    }

    [HttpPost]
    public async Task<ActionResult> AddAsync(ConferenceDetailsDto dto)
    {
        await _conferenceService.AddAsync(dto);
        return CreatedAtAction(nameof(Get), new {id = dto.Id}, null);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateAsync([FromRoute]Guid id, ConferenceDetailsDto dto)
    {
        dto.Id = id;
        await _conferenceService.UpdateAsync(dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAsync([FromRoute]Guid id)
    {
        await _conferenceService.DeleteAsync(id);
        return NoContent();
    }
}
