
using System.ComponentModel.DataAnnotations;

namespace Projekt07.Models;

public class ComponentType
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public required string Abbreviation { get; set; }

    [Required]
    [MaxLength(150)]
    public required string Name { get; set; }

    public ICollection<Component> Components { get; set; } = new List<Component>();
}