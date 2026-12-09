using Ecommerce_Revision.Models;

namespace Ecommerce_Revision.Repositories.Interfaces;

public interface ICustomerRepository
{
	Task<Customer?> GetByEmailAsync(string email);

	Task AddAsync(Customer customer);

	Task SaveChangesAsync();
}