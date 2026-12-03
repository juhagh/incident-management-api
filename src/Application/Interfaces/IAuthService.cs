using Domain.Entities;

namespace Application.Interfaces;

public interface IAuthService
{
    User? ValidateCredentials(string username, string password);
}