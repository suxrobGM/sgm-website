using System.Security.Cryptography;
using System.Text;

namespace SGM.WebApp.Services;

public static class CryptoUtils
{
    public static string Md5Hex(string input)
        => Convert.ToHexStringLower(MD5.HashData(Encoding.UTF8.GetBytes(input)));

    public static string HmacSha256Hex(string input, string key)
        => Convert.ToHexStringLower(
            HMACSHA256.HashData(Encoding.UTF8.GetBytes(key), Encoding.UTF8.GetBytes(input)));

    /// <summary>Constant-time comparison with one of the lower-case signatures above, whatever the case of the given one.</summary>
    public static bool FixedTimeEqualsHex(string expected, string actual)
        => FixedTimeEquals(expected, actual.ToLowerInvariant());

    /// <summary>Constant-time exact comparison; false when either side is empty.</summary>
    public static bool FixedTimeEquals(string? a, string? b)
        => !string.IsNullOrEmpty(a) && !string.IsNullOrEmpty(b)
            && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
}
