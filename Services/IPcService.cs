using Tutorial7.DTOs;

namespace Tutorial7.Services;

public interface IPcService
{
    Task<IEnumerable<PcDto>> GetAllPcsAsync();
    Task<PcDetailsDto?> GetPcWithComponentsAsync(int id);
    Task<PcDto> CreatePcAsync(CreatePcDto dto);
    Task<PcDto?> UpdatePcAsync(int id, CreatePcDto dto);
    Task<bool> DeletePcAsync(int id);
}
