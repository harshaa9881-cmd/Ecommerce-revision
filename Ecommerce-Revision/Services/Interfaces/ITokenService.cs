using Ecommerce_Revision.Models;

namespace Ecommerce_Revision.Services.Interfaces;

public interface ITokenService
{
    string GenerateToken(Customer customer, out DateTime expiresAt);
}