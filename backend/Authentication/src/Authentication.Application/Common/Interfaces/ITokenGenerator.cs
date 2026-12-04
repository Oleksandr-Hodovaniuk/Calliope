namespace Authentication.Application.Common.Interfaces;

public interface ITokenGenerator
{
    string Generate();
    string Hash(string token);
}
