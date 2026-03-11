using lab_1.Models;

namespace lab_1.Services;

public interface IAuthService
{
    User? Authenticate(string login, string password);
    void RegisterClient(Client client);
}