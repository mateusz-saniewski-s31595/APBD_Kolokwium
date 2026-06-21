namespace APBD_Kolokwium.DTOs;

public class VisitDto
{
    public DateTime date { get; set; }
    public ClientDto Client { get; set; }
    public MechanicDto Mechanic { get; set; }
    public List<VisitServiceDto> VisitServices { get; set; }
    
}

public class ClientDto
{
    public String first_name { get; set; }
    public String last_name { get; set; }
    public DateTime date_of_birth { get; set; }
}

public class MechanicDto
{
    public int mechanic_id { get; set; }
    public String licence_number { get; set; }
}

public class VisitServiceDto
{
    public decimal service_fee { get; set; }
}
