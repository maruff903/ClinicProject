namespace Domain.Modelse;

public class  QueueEvent
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public short EventType { get; set; }
    public DateTime CreatedAt { get; set; }
}
