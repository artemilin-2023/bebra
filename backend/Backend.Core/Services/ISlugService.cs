namespace Backend.Core.Services;

public interface ISlugService
{
    string Encode(long id);
    bool TryDecode(string slug, out long id);
}
