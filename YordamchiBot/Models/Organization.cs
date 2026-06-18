namespace YordamchiBot.Models;

public class Organization
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;        // Государственный / НКО / Международный
    public string Category { get; set; } = string.Empty;    // юридическая, медицина, образование...
    public string WhoHelps { get; set; } = string.Empty;    // кому помогают
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string HowToApply { get; set; } = string.Empty;
    public bool IsFree { get; set; } = true;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public bool IsActive { get; set; } = true;
}
