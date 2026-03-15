namespace Backend.Application.Options;

public class SqidsOptions
{
    public const string SectionName = "Sqids";

    public int MinLength { get; set; } = 7;
    public string? Alphabet { get; set; }
    public List<string> BlockList { get; set; } = [];
}
