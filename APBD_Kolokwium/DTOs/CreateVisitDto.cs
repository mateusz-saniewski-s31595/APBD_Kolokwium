namespace APBD_Kolokwium.DTOs;

public class CreateVisitDto
{
    public int client_id { get; set; }
    public CreateMechanicDto mechanic_licence_number { get; set; }
    public List<CreateServiceDto> Services { get; set; }
}

public class CreateMechanicDto
{
    public String licence_number { get; set; }
}

public class CreateServiceDto
{
    public String name { get; set; }
    public decimal base_fee { get; set; }
}