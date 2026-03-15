using Sqids;
using Microsoft.Extensions.Options;
using Backend.Application.Abstractions;

namespace Backend.Application.Services;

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

    public bool TryDecode(string slug, out long id)
    {
        if (_encoder.Decode(slug) is [var number] && slug == _encoder.Encode(number))
        {
            id = number;
            return true;
        }
        id = -1;
        return false;
    }
}