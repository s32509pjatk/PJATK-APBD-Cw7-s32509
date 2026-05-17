using Microsoft.AspNetCore.Mvc;
using Projekt07.DTOs;
using Projekt07.Services; // Katalog z Twoją warstwą logiki biznesowej

namespace Projekt07.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PcsController : ControllerBase
{
    private readonly IPcsService _pcsService; // Wstrzyknięty serwis zamiast bezpośredniego DbContextu

    public PcsController(IPcsService pcsService)
    {
        _pcsService = pcsService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PcDto>>> GetPcs()
    {
        var pcs = await _pcsService.GetAllPcsAsync();
        return Ok(pcs);
    }

    [HttpGet("{id:int}/components")]
    public async Task<ActionResult<PcDetailsDto>> GetPcComponents(int id)
    {
        // Tylko jedno zapytanie eliminujące problem podwójnego uderzania do bazy danych
        var pcDetails = await _pcsService.GetPcDetailsAsync(id);
        if (pcDetails == null)
        {
            return NotFound(new { Message = $"Komputer o Id {id} nie istnieje." });
        }

        return Ok(pcDetails);
    }

    [HttpPost]
    public async Task<ActionResult<PcDto>> CreatePc([FromBody] CreatePcRequest request)
    {
        var responseDto = await _pcsService.CreatePcAsync(request);
        return CreatedAtAction(nameof(GetPcComponents), new { id = responseDto.Id }, responseDto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePc(int id, [FromBody] UpdatePcRequest request)
    {
        var updated = await _pcsService.UpdatePcAsync(id, request);
        if (!updated)
        {
            return NotFound(new { Message = $"Komputer o Id {id} nie istnieje." });
        }

        // Zmiana z NoContent() na Ok() zgodnie z wymaganiem "200 OK - modyfikacja danych"
        return Ok(); 
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePc(int id)
    {
        var deleted = await _pcsService.DeletePcAsync(id);
        if (!deleted)
        {
            return NotFound(new { Message = $"Komputer o Id {id} nie istnieje." });
        }

        // Zostaje NoContent() zgodnie z wymaganiem "204 No Content - usunięcie danych"
        return NoContent(); 
    }
}