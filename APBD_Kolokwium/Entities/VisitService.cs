using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace APBD_Kolokwium.Entities;

[PrimaryKey(nameof(visit_id), nameof(service_id))]
public class VisitService
{
    public int visit_id { get; set; }
    public int service_id { get; set; }
    [Column(TypeName = "decimal(10,2)")]
    public decimal service_fee { get; set; }

    [ForeignKey(nameof(visit_id))]
    public Visit Visit { get; set; } = null!;
    [ForeignKey(nameof(service_id))]
    public Service Service { get; set; } = null!;
}