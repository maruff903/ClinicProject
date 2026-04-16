namespace Domain.Modelse;

public class Doctor
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Specialty { get; set; } = "";
    public bool IsActive { get; set; }
    public DateTime HireDate { get; set; }
}
