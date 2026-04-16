namespace Domain.DTOs.PatientDto;

public class PatientUpdateDto
{
    
    public string FullName { get; set; }=null!;
    public string Phone { get; set; }=null!;
    public DateTime? BirthDate { get; set; }
}
