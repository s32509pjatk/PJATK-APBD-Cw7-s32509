namespace Projekt07.DTOs;

public class PcDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public float Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
}