using Sqids;
using Microsoft.Extensions.Options;

namespace Backend.Core.Services;

public class SqidsSlugService : ISlugService
{
    private readonly SqidsEncoder<long> _encoder;

    public SqidsSlugService(IOptions<SqidsOptions> options)
    {
        _encoder = new SqidsEncoder<long>(new()
        {
            MinLength = options.Value.MinLength,
            Alphabet = string.IsNullOrWhiteSpace(options.Value.Alphabet) ? "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789" : options.Value.Alphabet,
            BlockList = options.Value.BlockList,

        });
    }

    public string Encode(long id) => _encoder.Encode(id);

    public long? Decode(string slug)
    {
        if (_encoder.Decode(slug) is [var number] && slug == _encoder.Encode(number))
            return number;
        return null;
    }
}