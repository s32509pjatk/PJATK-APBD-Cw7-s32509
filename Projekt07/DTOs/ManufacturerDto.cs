using System;

namespace Projekt07.DTOs;

public class ManufacturerDto
{
    public int Id { get; set; }
    public required string Abbreviation { get; set; }
    public required string FullName { get; set; }
    public DateOnly FoundationDate { get; set; }
}