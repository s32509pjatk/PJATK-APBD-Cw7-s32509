using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projekt07.Models;

public class PcComponent
{
    public int PcId { get; set; }
    
    [ForeignKey(nameof(PcId))]
    public Pc Pc { get; set; } = null!;

    [Column(TypeName = "char(10)")]
    [MaxLength(10)]
    public required string ComponentCode { get; set; }
    
    [ForeignKey(nameof(ComponentCode))]
    public Component Component { get; set; } = null!;

    public int Amount { get; set; }
}