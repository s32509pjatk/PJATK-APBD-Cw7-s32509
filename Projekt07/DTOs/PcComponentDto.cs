namespace Projekt07.DTOs;

public class PcComponentDto
{
    public int Amount { get; set; }
    public required ComponentDto Component { get; set; }
}