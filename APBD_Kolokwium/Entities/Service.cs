using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_Kolokwium.Entities;

public class Service
{
    [Key]
    public int service_id { get; set; }
    [MaxLength(100)]
    public String name { get; set; } = string.Empty;
    [Column(TypeName = "decimal(10,2)")]
    public decimal base_fee { get; set; }
    
    public ICollection<VisitService> VisitService { get; set; } = [];
}