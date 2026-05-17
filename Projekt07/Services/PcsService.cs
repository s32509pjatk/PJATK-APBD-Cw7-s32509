using Microsoft.EntityFrameworkCore;
using Projekt07.Data;
using Projekt07.DTOs;
using Projekt07.Models;

namespace Projekt07.Services;

public class PcsService : IPcsService
{
    private readonly AppDbContext _context;

    public PcsService(AppDbContext context)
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

    public async Task<PcDetailsDto?> GetPcDetailsAsync(int id)
    {
        return await _context.PCs
            .Where(p => p.Id == id)
            .Select(p => new PcDetailsDto
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock,
                Components = p.PcComponents.Select(pcComp => new PcComponentDto
                {
                    Amount = pcComp.Amount,
                    Component = new ComponentDto
                    {
                        Code = pcComp.Component.Code,
                        Name = pcComp.Component.Name,
                        Description = pcComp.Component.Description,
                        Manufacturer = new ManufacturerDto
                        {
                            Id = pcComp.Component.ComponentManufacturer.Id,
                            Abbreviation = pcComp.Component.ComponentManufacturer.Abbreviation,
                            FullName = pcComp.Component.ComponentManufacturer.FullName,
                            FoundationDate = pcComp.Component.ComponentManufacturer.FoundationDate
                        },
                        Type = new TypeDto
                        {
                            Id = pcComp.Component.ComponentType.Id,
                            Abbreviation = pcComp.Component.ComponentType.Abbreviation,
                            Name = pcComp.Component.ComponentType.Name
                        }
                    }
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PcDto> CreatePcAsync(CreatePcRequest request)
    {
        var newPc = new Pc
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            Stock = request.Stock,
            CreatedAt = request.CreatedAt
        };

        _context.PCs.Add(newPc);
        await _context.SaveChangesAsync();

        return new PcDto
        {
            Id = newPc.Id,
            Name = newPc.Name,
            Weight = newPc.Weight,
            Warranty = newPc.Warranty,
            CreatedAt = newPc.CreatedAt,
            Stock = newPc.Stock
        };
    }

    public async Task<bool> UpdatePcAsync(int id, UpdatePcRequest request)
    {
        var pc = await _context.PCs.FirstOrDefaultAsync(p => p.Id == id);
        if (pc == null) return false;

        pc.Name = request.Name;
        pc.Weight = request.Weight;
        pc.Warranty = request.Warranty;
        pc.Stock = request.Stock;
        pc.CreatedAt = request.CreatedAt;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeletePcAsync(int id)
    {
        var pc = await _context.PCs.FirstOrDefaultAsync(p => p.Id == id);
        if (pc == null) return false;

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
        return true;
    }
}