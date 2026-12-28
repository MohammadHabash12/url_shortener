using System.Security.Cryptography;

namespace url_shortener.Services;

public static class ShortCodeGenerator
{
    private const string Alphabet =
        "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

    private const long MinId = 56_800_235_584L;      // 62^6
    private const long MaxId = 3_521_614_606_207L;   // 62^7 - 1
    private const ulong RangeSize = MaxId - MinId + 1;
    private const ulong Mask = (1UL << 42) - 1;      // smallest 2^n covering the range

    public static long NewId()
    {
        Span<byte> bytes = stackalloc byte[8];
        ulong value;

        do
        {
            RandomNumberGenerator.Fill(bytes);
            value = BitConverter.ToUInt64(bytes) & Mask;
        }
        while (value >= RangeSize);   // reject, don't use %

        return MinId + (long)value;
    }

    public static string Encode(long id)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(id, MinId);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(id, MaxId);

        Span<char> code = stackalloc char[7];

        for (var i = 6; i >= 0; i--)
        {
            code[i] = Alphabet[(int)(id % 62)];
            id /= 62;
        }

        return new string(code);
    }
}