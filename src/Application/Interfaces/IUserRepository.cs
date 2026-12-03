using Domain.Entities;

namespace Application.Interfaces;

public interface IUserRepository
{
    User? FindByUsername(string username);
}