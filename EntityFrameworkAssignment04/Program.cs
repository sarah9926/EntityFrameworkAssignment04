using EntityFrameworkAssignment04.Contexts;
using EntityFrameworkAssignment04.Enums;
using EntityFrameworkAssignment04.Models;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkAssignment04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AppDbContext context = new AppDbContext();

            bool exit = false;

            while (!exit)
            {
                Console.Clear();

                Console.WriteLine("======================================");
                Console.WriteLine("       National Bank - Management");
                Console.WriteLine("======================================");
                Console.WriteLine("  1) Add a new Customer");
                Console.WriteLine("  2) Open a new Account for a Customer");
                Console.WriteLine("  3) Update Account Status (Active / Closed)");
                Console.WriteLine("  4) Remove an Account from a Customer");
                Console.WriteLine("  5) List all Customers (with accounts)");
                Console.WriteLine("  0) Exit");
                Console.WriteLine("--------------------------------------");

                int choice = ReadInt("Enter choice: ", 0, 5);

                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        AddCustomer(context);
                        break;

                    case 2:
                        OpenAccount(context);
                        break;

                    case 3:
                        UpdateAccountStatus(context);
                        break;

                    case 4:
                        RemoveAccountFromCustomer(context);
                        break;

                    case 5:
                        ListCustomers(context);
                        break;

                    case 0:
                        exit = true;
                        Console.WriteLine("Exiting...");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "Press any key to return to the menu...");

                    Console.ReadKey();
                }
            }
        }

        static void AddCustomer(AppDbContext context)
        {
            Console.WriteLine("--- Add New Customer ---");

            string fullName = ReadRequired("Full Name: ");
            string nationalId = ReadRequired("National ID: ");
            DateTime dateOfBirth = ReadDate("Date of Birth (yyyy-MM-dd): ");
            string email = ReadEmail("Email: ");
            string phone = ReadRequired("Phone: ");
            string address = ReadRequired("Address: ");

            Console.WriteLine("Customer Type:");
            Console.WriteLine("  1) Individual");
            Console.WriteLine("  2) Business");

            int choice = ReadInt("Choice: ", 1, 2);
            CustomerType customerType = (CustomerType)choice;

            bool exists = context.Customers
                .Any(c => c.NationalId == nationalId);

            if (exists)
            {
                Console.WriteLine("Error: National ID already exists.");
                return;
            }

            Customer customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dateOfBirth,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = customerType
            };

            context.Customers.Add(customer);
            context.SaveChanges();

            Console.WriteLine(
                $"Customer created successfully. CustomerId = {customer.Id}");
        }


        
        static void OpenAccount(AppDbContext context)
        {
            Console.WriteLine("--- Open New Account ---");

            string accountNumber = ReadRequired("Account Number: ");

            Console.WriteLine("Account Type:");
            Console.WriteLine("  1) Savings");
            Console.WriteLine("  2) Current");
            Console.WriteLine("  3) Business");

            int accountChoice = ReadInt("Choice: ", 1, 3);
            AccountType accountType = (AccountType)accountChoice;

            string branchCode = ReadRequired("Branch Code: ").ToUpper();

            int customerId = ReadInt("Customer Id: ", 1, int.MaxValue);

            Console.WriteLine("Ownership Role:");
            Console.WriteLine("  1) Primary");
            Console.WriteLine("  2) CoHolder");

            int ownershipChoice = ReadInt("Choice: ", 1, 2);
            OwnershipType ownershipType = (OwnershipType)ownershipChoice;

            Branch? branch = context.Branches
                .FirstOrDefault(b => b.Code == branchCode);

            if (branch == null)
            {
                Console.WriteLine(
                    $"Error: Branch '{branchCode}' does not exist.");
                return;
            }

            Customer? customer = context.Customers
                .FirstOrDefault(c => c.Id == customerId);

            if (customer == null)
            {
                Console.WriteLine(
                    $"Error: Customer {customerId} does not exist.");
                return;
            }

            Account? account = context.Accounts
                .FirstOrDefault(a => a.AccountNumber == accountNumber);

            if (account != null)
            {
                if (account.BranchCode != branchCode)
                {
                    Console.WriteLine(
                        "Error: Account belongs to a different branch.");
                    return;
                }

                bool alreadyLinked = context.CustomerAccounts.Any(
                    ca => ca.AccountNumber == accountNumber
                       && ca.CustomerId == customerId);

                if (alreadyLinked)
                {
                    Console.WriteLine(
                        "Error: Customer is already linked to this account.");
                    return;
                }

                bool hasPrimary = context.CustomerAccounts.Any(
                    ca => ca.AccountNumber == accountNumber
                       && ca.OwnershipType == OwnershipType.Primary);

                if (ownershipType == OwnershipType.Primary && hasPrimary)
                {
                    Console.WriteLine(
                        "Error: This account already has a primary owner.");
                    return;
                }

                if (ownershipType == OwnershipType.CoHolder && !hasPrimary)
                {
                    Console.WriteLine(
                        "Error: The account must have a primary owner first.");
                    return;
                }
            }
            else
            {
                if (ownershipType == OwnershipType.CoHolder)
                {
                    Console.WriteLine(
                        "Error: A new account must start with a Primary owner.");
                    return;
                }

                account = new Account
                {
                    AccountNumber = accountNumber,
                    CurrentBalance = 0,
                    AccountType = accountType,
                    OpeningDate = DateTime.Today,
                    BranchCode = branchCode
                };

                context.Accounts.Add(account);
            }

            // Create ownership relationship
            CustomerAccount customerAccount = new CustomerAccount
            {
                CustomerId = customerId,
                AccountNumber = accountNumber,
                OwnershipType = ownershipType,
                OwnershipStartDate = DateTime.Today,
                AccountStatus = AccountStatus.Active
            };

            context.CustomerAccounts.Add(customerAccount);
            context.SaveChanges();

            if (ownershipType == OwnershipType.Primary)
            {
                Console.WriteLine(
                    $"Account '{accountNumber}' created and linked to customer {customerId} as Primary owner.");
            }
            else
            {
                Console.WriteLine(
                    $"Customer {customerId} linked to account '{accountNumber}' as CoHolder.");
            }
        }



        static void UpdateAccountStatus(AppDbContext context)
        {
            Console.WriteLine("--- Update Account Status ---");

            string accountNumber = ReadRequired("Account Number: ");

            int customerId = ReadInt("Customer Id: ", 1, int.MaxValue);

            CustomerAccount? customerAccount =
                context.CustomerAccounts.FirstOrDefault(
                    ca => ca.AccountNumber == accountNumber
                       && ca.CustomerId == customerId);

            if (customerAccount == null)
            {
                Console.WriteLine(
                    "Error: This customer is not linked to this account.");
                return;
            }

            Console.WriteLine("New Status:");
            Console.WriteLine("  1) Active");
            Console.WriteLine("  2) Closed");

            int choice = ReadInt("Choice: ", 1, 2);

            customerAccount.AccountStatus = (AccountStatus)choice;

            context.SaveChanges();

            Console.WriteLine(
                $"Status updated to {customerAccount.AccountStatus}.");
        }



        static void RemoveAccountFromCustomer(AppDbContext context)
        {
            Console.WriteLine("--- Remove Account From Customer ---");

            string accountNumber = ReadRequired("Account Number: ");

            int customerId = ReadInt("Customer Id: ", 1, int.MaxValue);

            CustomerAccount? customerAccount =
                context.CustomerAccounts.FirstOrDefault(
                    ca => ca.AccountNumber == accountNumber
                       && ca.CustomerId == customerId);

            if (customerAccount == null)
            {
                Console.WriteLine(
                    "Error: This customer is not linked to this account.");
                return;
            }

            context.CustomerAccounts.Remove(customerAccount);
            context.SaveChanges();

            Console.WriteLine("Ownership link deleted.");

            bool hasOtherOwners = context.CustomerAccounts.Any(
                ca => ca.AccountNumber == accountNumber);

            if (!hasOtherOwners)
            {
                Account? account = context.Accounts
                    .FirstOrDefault(a => a.AccountNumber == accountNumber);

                if (account != null)
                {
                    context.Accounts.Remove(account);
                    context.SaveChanges();

                    Console.WriteLine(
                        $"That was the last owner - account '{accountNumber}' was also removed.");
                }
            }
        }



        static void ListCustomers(AppDbContext context)
        {
            Console.WriteLine("--- All Customers ---");

            var customers = context.Customers
                .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                        .ThenInclude(a => a.Branch)
                .OrderBy(c => c.Id)
                .ToList();

            if (customers.Count == 0)
            {
                Console.WriteLine("No customers found.");
                return;
            }

            foreach (Customer customer in customers)
            {
                Console.WriteLine(
                    $"\n#{customer.Id} {customer.FullName} ({customer.CustomerType})");

                if (customer.CustomerAccounts.Count == 0)
                {
                    Console.WriteLine("   (no accounts)");
                    continue;
                }

                foreach (CustomerAccount customerAccount
                         in customer.CustomerAccounts)
                {
                    Account account = customerAccount.Account;

                    Console.WriteLine(
                        $"   {account.AccountNumber}  " +
                        $"{account.AccountType}  " +
                        $"Balance: {account.CurrentBalance:N2}  " +
                        $"{customerAccount.OwnershipType}  " +
                        $"{customerAccount.AccountStatus}  " +
                        $"@ {account.Branch.Name}");
                }
            }
        }



        static string ReadRequired(string message)
        {
            while (true)
            {
                Console.Write(message);

                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Error: This field cannot be empty.");
            }
        }



        static int ReadInt(string message, int min, int max)
        {
            while (true)
            {
                Console.Write(message);

                string? input = Console.ReadLine();

                if (int.TryParse(input, out int value)
                    && value >= min
                    && value <= max)
                {
                    return value;
                }

                Console.WriteLine(
                    $"Error: Enter a number between {min} and {max}.");
            }
        }


        static DateTime ReadDate(string message)
        {
            while (true)
            {
                Console.Write(message);

                string? input = Console.ReadLine();

                if (DateTime.TryParseExact(
                    input,
                    "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime date))
                {
                    if (date.Date <= DateTime.Today)
                    {
                        return date;
                    }
                }

                Console.WriteLine(
                    "Error: Enter a valid date in yyyy-MM-dd format.");
            }
        }


        static string ReadEmail(string message)
        {
            while (true)
            {
                string email = ReadRequired(message);

                if (email.Contains('@') && email.Contains('.'))
                {
                    return email;
                }

                Console.WriteLine("Error: Enter a valid email address.");
            }
        }
    }
}
