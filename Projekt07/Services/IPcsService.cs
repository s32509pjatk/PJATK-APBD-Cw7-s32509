using Projekt07.DTOs;

namespace Projekt07.Services;

public interface IPcsService
{
    Task<IEnumerable<PcDto>> GetAllPcsAsync();
    Task<PcDetailsDto?> GetPcDetailsAsync(int id);
    Task<PcDto> CreatePcAsync(CreatePcRequest request);
    Task<bool> UpdatePcAsync(int id, UpdatePcRequest request);
    Task<bool> DeletePcAsync(int id);
}