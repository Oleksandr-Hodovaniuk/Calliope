using Authentication.Application.Common.Interfaces;
using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace Authentication.Infrastructure.Services;

internal class TokenGenerator : ITokenGenerator
{
    public string Generate()
    {
        return Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));
    }

    public string Hash(string token)
    {
        var tokenBytes = Encoding.UTF8.GetBytes(token);
        var hashBytes = SHA256.HashData(tokenBytes);

        return Convert.ToHexString(hashBytes);
    }
}
