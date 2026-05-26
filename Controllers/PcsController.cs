using Microsoft.AspNetCore.Mvc;
using Tutorial7.DTOs;
using Tutorial7.Services;

namespace Tutorial7.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PcsController(IPcService pcService)
    {
        _pcService = pcService;
    }

    // GET api/pcs
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pcs = await _pcService.GetAllPcsAsync();
        return Ok(pcs);
    }

    // GET api/pcs/{id}/components
    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetComponents(int id)
    {
        var pc = await _pcService.GetPcWithComponentsAsync(id);
        if (pc == null)
            return NotFound($"PC with id {id} not found.");

        return Ok(pc);
    }

    // POST api/pcs
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePcDto dto)
    {
        var created = await _pcService.CreatePcAsync(dto);
        return CreatedAtAction(nameof(GetComponents), new { id = created.Id }, created);
    }

    // PUT api/pcs/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreatePcDto dto)
    {
        var updated = await _pcService.UpdatePcAsync(id, dto);
        if (updated == null)
            return NotFound($"PC with id {id} not found.");

        return Ok(updated);
    }

    // DELETE api/pcs/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pcService.DeletePcAsync(id);
        if (!deleted)
            return NotFound($"PC with id {id} not found.");

        return NoContent();
    }
}
