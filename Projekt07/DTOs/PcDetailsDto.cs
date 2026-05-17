
namespace Projekt07.DTOs;

public class PcDetailsDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public float Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    public ICollection<PcComponentDto> Components { get; set; } = new List<PcComponentDto>();
}