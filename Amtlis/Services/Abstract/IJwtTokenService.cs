using Amtlis.Models;

namespace Amtlis.Services.Abstract;

public interface IJwtTokenService
{
    string CreateToken(User user);
}
