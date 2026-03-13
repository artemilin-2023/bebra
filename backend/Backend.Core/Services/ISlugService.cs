namespace Backend.Core.Services;

public interface ISlugService
{
    string Encode(long id);
    long? Decode(string slug);
}
