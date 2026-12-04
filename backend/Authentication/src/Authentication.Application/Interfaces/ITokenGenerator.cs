namespace Authentication.Application.Interfaces;

public interface ITokenGenerator
{
    string Generate();
    string Hash(string token);
}
