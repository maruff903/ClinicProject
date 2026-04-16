namespace Domain.Modelse;

public class Patient
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime BirthDate { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreateAt { get; set; }
}
