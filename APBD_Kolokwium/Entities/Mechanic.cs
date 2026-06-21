using System.ComponentModel.DataAnnotations;

namespace APBD_Kolokwium.Entities;

public class Mechanic
{
    [Key]
    public int mechanic_id { get; set; }
    [MaxLength(100)]
    public String first_name { get; set; } = string.Empty;
    [MaxLength(100)]
    public String last_name { get; set; } = string.Empty;
    [MaxLength(14)]
    public String licence_number { get; set; } = string.Empty;
    
    public ICollection<Visit> Visit { get; set; } = [];
}