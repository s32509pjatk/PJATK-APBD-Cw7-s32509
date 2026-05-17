namespace Projekt07.DTOs;

public class ComponentDto
{
    public required string Code { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required ManufacturerDto Manufacturer { get; set; }
    public required TypeDto Type { get; set; }
}