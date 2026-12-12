using G_NET106_efcore_04.Entities;
using G_NET106_efcore_04.Enums;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Net.Mail;

namespace G_NET106_efcore_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var dbContext = new BankDbContext();
            while (true)
            {
                Console.WriteLine("National Bank : ");
                Console.WriteLine("1) Add a new Customer");
                Console.WriteLine("2) Open a new Account for a Customer");
                Console.WriteLine("3) Update Account Status (Active / Closed)");
                Console.WriteLine("4) Remove an Account from a Customer");
                Console.WriteLine("5) List all Customers (with accounts)");
                Console.WriteLine("0) Exit");
                int choice = ReadIntInRange("Enter choice: ", 0, 5);
                Console.WriteLine();
                if (choice == 0)
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }
                switch (choice)
                {
                    case 1:
                        AddCustomer(dbContext);
                        break;
                    case 2:
                        OpenAccountForCustomer(dbContext);
                        break;
                    case 3:
                        UpdateAccountStatus(dbContext);
                        break;
                    case 4:
                        RemoveAccountFromCustomer(dbContext);
                        break;
                    case 5:
                        ListAllCustomers(dbContext);
                        break;
                }
                Console.WriteLine();
                Console.Write("Press any key to return to the menu");
                Console.ReadKey(true);
            }
        }
        static void AddCustomer(BankDbContext dbContext)
        {
            Console.WriteLine("Add New Customer:");
            string fullName = ReadRequiredText("Full Name : ");
            string nationalId = ReadNationalId("National ID : ");
            DateOnly dateOfBirth = ReadDate("Date of Birth : (yyyy-MM-dd) ");
            string email = ReadEmail("Email : ");
            string phone = ReadPhone("Phone : ");
            string address = ReadRequiredText("Address : ");
            Console.WriteLine("Customer Type:");
            Console.WriteLine("1) Individual");
            Console.WriteLine("2) Business");
            CustomerType customerType = (CustomerType)ReadIntInRange("Choice: ", 1, 2);

            if (dbContext.Customers.Any(c => c.NationalId == nationalId))
            {
                WriteError($"A customer with National ID '{nationalId}' already exists");
                return;
            }
            if (dbContext.Customers.Any(c => c.Email == email))
            {
                WriteError($"A customer with email '{email}' already exists");
                return;
            }
            var customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dateOfBirth,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = customerType
            };
            dbContext.Customers.Add(customer);
            dbContext.SaveChanges();
            WriteSuccess($"Customer created successfully. CustomerId = {customer.Id}");
        }
        static void OpenAccountForCustomer(BankDbContext dbContext)
        {
            Console.WriteLine("Open New Account : ");
            string accountNumber = ReadRequiredText("Account Number : ");
            Console.WriteLine("Account Type:");
            Console.WriteLine("1) Savings");
            Console.WriteLine("2) Current");
            Console.WriteLine("3) Business");
            AccountType accountType = (AccountType)ReadIntInRange("Choice: ", 1, 3);
            string branchCode = ReadRequiredText("Branch Code : ");
            int customerId = ReadPositiveInt("Customer Id : ");
            Console.WriteLine("Ownership Role:");
            Console.WriteLine("1) Primary");
            Console.WriteLine("2) CoHolder");
            OwnershipType ownershipType = (OwnershipType)ReadIntInRange("Choice: ", 1, 2);
            Console.WriteLine($"Validating branch '{branchCode}' and customer #{customerId}");

            var branch = dbContext.Branches.FirstOrDefault(b => b.Code == branchCode);
            if (branch is null)
            {
                WriteError($"Branch '{branchCode}' does not exist");
                return;
            }
            if (!dbContext.Customers.Any(c => c.Id == customerId))
            {
                WriteError($"Customer :{customerId} does not exist");
                return;
            }
            if (dbContext.Accounts.Any(a => a.AccountNumber == accountNumber))
            {
                WriteError($"Account '{accountNumber}' already exists");
                return;
            }
            var now = DateTime.Now;
            var account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                CurrentBalance = 0m,
                OpeningDate = now,
                BranchCode = branch.Code
            };
            var customerAccount = new CustomerAccount
            {
                CustomerId = customerId,
                AccountNumber = accountNumber,
                OwnershipType = ownershipType,
                OwnershipStartDate = now,
                AccountStatus = AccountStatus.Active
            };
            dbContext.Accounts.Add(account);
            dbContext.CustomerAccounts.Add(customerAccount);
            dbContext.SaveChanges();
            WriteSuccess($"Account '{accountNumber}' created and linked to customer {customerId} as {ownershipType} owner");
        }
        static void UpdateAccountStatus(BankDbContext dbContext)
        {
            Console.WriteLine("Update Account Status:");
            string accountNumber = ReadRequiredText("Account Number : ");
            int customerId = ReadPositiveInt("Customer Id : ");
            var link = dbContext.CustomerAccounts
                .FirstOrDefault(ca => ca.CustomerId == customerId && ca.AccountNumber == accountNumber);
            if (link is null)
            {
                WriteError($"No ownership link found for customer :{customerId} and account :{accountNumber}");
                return;
            }
            Console.WriteLine("New Status:");
            Console.WriteLine("1) Active");
            Console.WriteLine("2) Closed");
            AccountStatus newStatus = (AccountStatus)ReadIntInRange("Choice: ", 1, 2);
            link.AccountStatus = newStatus;
            dbContext.SaveChanges();
            WriteSuccess($"Status updated to :{newStatus}");
        }
        static void RemoveAccountFromCustomer(BankDbContext dbContext)
        {
            Console.WriteLine("Remove Account From Customer:");
            string accountNumber = ReadRequiredText("Account Number : ");
            int customerId = ReadPositiveInt("Customer Id : ");
            Console.WriteLine();
            var link = dbContext.CustomerAccounts.FirstOrDefault(ca => ca.CustomerId == customerId && ca.AccountNumber == accountNumber);
            if (link is null)
            {
                WriteError($"No ownership link found for customer :{customerId} and account '{accountNumber}'");
                return;
            }
            dbContext.CustomerAccounts.Remove(link);
            dbContext.SaveChanges();
            WriteSuccess("Ownership link deleted");

            bool hasOtherOwners = dbContext.CustomerAccounts.Any(ca => ca.AccountNumber == accountNumber);
            if (!hasOtherOwners)
            {
                var account = dbContext.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
                if (account is not null)
                {
                    dbContext.Accounts.Remove(account);
                    dbContext.SaveChanges();
                    WriteSuccess($"account :{accountNumber} also removed");
                }
            }
        }
        static void ListAllCustomers(BankDbContext dbContext)
        {
            Console.WriteLine("All Customers : ");
            Console.WriteLine();
            var customers = dbContext.Customers.AsNoTracking().Include(c => c.CustomerAccounts).ThenInclude(ca => ca.Account).ThenInclude(a => a.Branch).OrderBy(c => c.Id).ToList();
            if (customers.Count == 0)
            {
                Console.WriteLine("No customers found");
                return;
            }
            foreach (var customer in customers)
            {
                Console.WriteLine($"#{customer.Id} {customer.FullName} ({customer.CustomerType})");
                if (customer.CustomerAccounts.Count == 0)
                {
                    Console.WriteLine("no accounts");
                    continue;
                }
                foreach (var link in customer.CustomerAccounts)
                {
                    Console.WriteLine(
                        $"{link.AccountNumber,-10} {link.Account.AccountType,-9} Balance: {link.Account.CurrentBalance,11:N2}  {link.OwnershipType,-8} {link.AccountStatus,-7} @ {link.Account.Branch.Name}");
                }
            }
        }

        static string ReadRequiredText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input))
                    return input;
                WriteError("This field cannot be empty");
            }
        }
        static string ReadNationalId(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input) && input.Length >= 6 && input.Length <= 20 && input.All(char.IsDigit))
                    return input;
                WriteError("National ID must be 6 to 20 digits");
            }
        }
        static DateOnly ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (DateOnly.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
                    && date <= DateOnly.FromDateTime(DateTime.Today))
                {
                    return date;
                }
                WriteError("Invalid dat  Use yyyy-MM-dd and not in the future");
            }
        }
        static string ReadEmail(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input) && MailAddress.TryCreate(input, out _) && input.Contains('.'))
                    return input;
                WriteError("Please enter a valid email address");
            }
        }
        static string ReadPhone(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input) && input.Length >= 7 && input.Length <= 20 && input.All(char.IsDigit))
                    return input;
                WriteError("Phone number must be 7 to 20 digits");
            }
        }
        static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine()?.Trim(), out int value) && value > 0)
                    return value;
                WriteError("Please enter a valid positive number");
            }
        }
        static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine()?.Trim(), out int value) && value >= min && value <= max)
                    return value;
                WriteError($"Please enter a number between {min} and {max}");
            }
        }
        static void WriteSuccess(string message)
        {
            Console.WriteLine(message);
        }
        static void WriteError(string message)
        {
            Console.WriteLine(message);
        }
    }
}
