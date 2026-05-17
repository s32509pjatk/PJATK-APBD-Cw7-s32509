
using System.ComponentModel.DataAnnotations;

namespace Projekt07.Models;

public class ComponentManufacturer
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public required string Abbreviation { get; set; }

    [Required]
    [MaxLength(300)]
    public required string FullName { get; set; }

    public DateOnly FoundationDate { get; set; }

    public ICollection<Component> Components { get; set; } = new List<Component>();
}