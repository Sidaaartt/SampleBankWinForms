using SampleBankWinForms.Models;
using System.Linq;

namespace SampleBankWinForms.Services
{
    public class UserService
    {
        public bool ValidateUser(string email, string password)
        {
            return BankAccountDbContext.BankAccounts
                .Any(a => a.Email.Equals(email, StringComparison.OrdinalIgnoreCase)
                       && a.Password == password);
        }
    }
}
