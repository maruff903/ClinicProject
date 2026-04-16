namespace Domain.DTOs.DoctorDto;

public class UpdateDoctorDto
{
    public string FullName { get; set; } = "";
    public string Specialty { get; set; } = "";
    public DateTime HireDate { get; set; }
}
