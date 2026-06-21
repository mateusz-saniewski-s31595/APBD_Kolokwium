using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD_Kolokwium.Entities;

public class Client
{
    [Key]
    public int client_id { get; set; }
    [MaxLength(100)]
    public String first_name { get; set; } = string.Empty;
    [MaxLength(100)]
    public String last_name { get; set; } = string.Empty;
    [Column(TypeName = "datetime")]
    public DateTime date_of_birth { get; set; }
    
    public ICollection<Visit> Visit { get; set; } = [];
}