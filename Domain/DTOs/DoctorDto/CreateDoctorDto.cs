namespace Domain.DTOs.DoctorDto;

public class CreateDoctorDto
{
    public string FullName { get; set; }="";
    public string Specialty { get; set; }="";
    public DateTime HireDate { get; set; }
}
