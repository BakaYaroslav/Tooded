using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tooded_2;
public class Toode
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public string Toodenimetus { get; set; } = "";
    public int Kogus { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal Hind { get; set; }
    public int KategooriaId { get; set; }
    public Kategooria Kategooria { get; set; } = null!;
    public string? Pilt { get; set; }

    public int GarantiiKuudes { get; set; } = 24;
}
