namespace Backend.Application.Abstractions;

public interface ISlugService
{
    string Encode(long id);
    bool TryDecode(string slug, out long id);
}
