namespace ZadaniePR.Entities;

public class BedAssignment
{
    public int Id { get; set; }
    public string PatientPesel { get; set; } = null!;
    public int BedId { get; set; }
    public DateTime From { get; set; }
    public DateTime? To { get; set; }

    public Patient Patient { get; set; } = null!;
    public Bed Bed { get; set; } = null!;
}