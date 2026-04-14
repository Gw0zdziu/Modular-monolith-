using Confab.Modules.Conferences.Core.DTO;
using Confab.Modules.Conferences.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace Confab.Modules.Conferences.Api.Controllers;

internal class HostsController : BaseController
{
    private readonly IHostService _hostService;

    public HostsController(IHostService hostService)
    {
        _hostService = hostService;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<HostDetailsDto>> Get(Guid id)
    {
        return OkOrNotFound(await _hostService.GetAsync(id));
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<HostDto>>> BrowseAsync()
    {
        return Ok(await _hostService.BrowseAsync());
    }

    [HttpPost]
    public async Task<ActionResult> AddAsync(HostDto dto)
    {
        await _hostService.AddAsync(dto);
        return CreatedAtAction(nameof(Get), new {id = dto.Id}, null);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateAsync([FromRoute]Guid id, HostDetailsDto dto)
    {
        dto.Id = id;
        await _hostService.UpdateAsync(dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAsync([FromRoute]Guid id)
    {
        await _hostService.DeleteAsync(id);
        return NoContent();
    }

}
