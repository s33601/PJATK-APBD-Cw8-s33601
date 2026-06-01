namespace ZadaniePR.Entities;

public class Room
{
    public string Id { get; set; } = null!;
    public int WardId { get; set; }
    public bool HasTv { get; set; }

    public Ward Ward { get; set; } = null!;
    public ICollection<Bed> Beds { get; set; } = new List<Bed>();
}