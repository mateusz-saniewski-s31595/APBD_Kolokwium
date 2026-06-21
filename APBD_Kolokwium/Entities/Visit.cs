using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_Kolokwium.Entities;

public class Visit
{
    [Key]
    public int visit_id { get; set; }
    public int client_id { get; set; }
    public int mechanic_id { get; set; }
    [Column(TypeName = "datetime")]
    public DateTime date { get; set; }
    
    [ForeignKey(nameof(client_id))]
    public Client Client { get; set; } = null!;
    [ForeignKey(nameof(mechanic_id))]
    public Mechanic Mechanic { get; set; } = null!;
    
    public ICollection<VisitService> VisitServices { get; set; } = [];
}