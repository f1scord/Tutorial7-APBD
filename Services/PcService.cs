using Microsoft.EntityFrameworkCore;
using Tutorial7.Data;
using Tutorial7.DTOs;
using Tutorial7.Models;

namespace Tutorial7.Services;

public class PcService : IPcService
{
    private readonly AppDbContext _context;

    public PcService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PcDto>> GetAllPcsAsync()
    {
        return await _context.PCs
            .Select(p => new PcDto
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock
            })
            .ToListAsync();
    }

    public async Task<PcDetailsDto?> GetPcWithComponentsAsync(int id)
    {
        var pc = await _context.PCs
            .Where(p => p.Id == id)
            .Select(p => new PcDetailsDto
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock,
                Components = p.PcComponents.Select(pc => new PcComponentDto
                {
                    Amount = pc.Amount,
                    Component = new ComponentDto
                    {
                        Code = pc.Component.Code,
                        Name = pc.Component.Name,
                        Description = pc.Component.Description,
                        Manufacturer = new ManufacturerDto
                        {
                            Id = pc.Component.Manufacturer.Id,
                            Abbreviation = pc.Component.Manufacturer.Abbreviation,
                            FullName = pc.Component.Manufacturer.FullName,
                            FoundationDate = pc.Component.Manufacturer.FoundationDate
                        },
                        Type = new ComponentTypeDto
                        {
                            Id = pc.Component.Type.Id,
                            Abbreviation = pc.Component.Type.Abbreviation,
                            Name = pc.Component.Type.Name
                        }
                    }
                }).ToList()
            })
            .FirstOrDefaultAsync();

        return pc;
    }

    public async Task<PcDto> CreatePcAsync(CreatePcDto dto)
    {
        var pc = new Pc
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();

        return new PcDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<PcDto?> UpdatePcAsync(int id, CreatePcDto dto)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc == null) return null;

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await _context.SaveChangesAsync();

        return new PcDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<bool> DeletePcAsync(int id)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc == null) return false;

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();

        return true;
    }
}
