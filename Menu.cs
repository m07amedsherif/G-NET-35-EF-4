using G_NET_35_EF_4.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_35_EF_4
{
    public enum CustomerType
    {
        Individual = 1,
        Business = 2
    }

    public enum AccountType
    {
        Saving = 1,
        Current = 2,
        Business = 3
    }

    public enum AccountStatus
    {
        Active = 1,
        Inactive = 2
    }

    public enum OwnershipType
    {
        Primary = 1,
        CoHolder = 2
    }

    public static class Menu
    {
        // Main menu options
        public static void displayMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== Bank System Menu =====");
                Console.WriteLine("1. Add a new Customer");
                Console.WriteLine("2. Open a new Account for a Customer");
                Console.WriteLine("3. Update Account Status");
                Console.WriteLine("4. Remove an Account from a Customer");
                Console.WriteLine("5. List all Customers with Accounts");
                Console.WriteLine("0. Exit");
                Console.Write("Choose option: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    FriendlyPause("Invalid input. Please enter a number.");
                    continue;
                }

                using AppDbContext context = new AppDbContext();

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
                        ListCustomersWithAccounts(context);
                        break;

                    case 0:
                        Console.WriteLine("Goodbye!");
                        return;

                    default:
                        FriendlyPause("Invalid option. Please choose from the menu.");
                        break;
                }
            }
        }

        //Helper methods for input and display
        static string ReadRequiredString(string message)
        {
            while (true)
            {
                Console.Write(message);
                string value = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(value))
                    return value.Trim();

                Console.WriteLine("This field is required.");
            }
        }

        static int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (int.TryParse(input, out int value))
                    return value;

                Console.WriteLine("Invalid number. Please try again.");
            }
        }

        static DateTime ReadDate(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (DateTime.TryParse(input, out DateTime value))
                    return value;

                Console.WriteLine("Invalid date. Please use yyyy-mm-dd format.");
            }
        }

        static void FriendlyPause(string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
                Console.WriteLine(message);

            Console.WriteLine();
            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey();
        }

        static CustomerType ReadCustomerType()
        {
            Console.WriteLine("1. Individual");
            Console.WriteLine("2. Business");

            int choice = ReadInt("Choose customer type: ");

            while (choice < 1 || choice > 2)
            {
                Console.WriteLine("Invalid choice.");
                choice = ReadInt("Choose customer type: ");
            }

            return (CustomerType)choice;
        }

        static AccountType ReadAccountType()
        {
            Console.WriteLine("1. Saving");
            Console.WriteLine("2. Current");
            Console.WriteLine("3. Business");

            int choice = ReadInt("Choose account type: ");

            while (choice < 1 || choice > 3)
            {
                Console.WriteLine("Invalid choice.");
                choice = ReadInt("Choose account type: ");
            }

            return (AccountType)choice;
        }

        static OwnershipType ReadOwnershipType()
        {
            Console.WriteLine("1. Primary");
            Console.WriteLine("2. CoHolder");

            int choice = ReadInt("Choose ownership role: ");

            while (choice < 1 || choice > 2)
            {
                Console.WriteLine("Invalid choice.");
                choice = ReadInt("Choose ownership role: ");
            }

            return (OwnershipType)choice;
        }

        static AccountStatus ReadAccountStatus()
        {
            Console.WriteLine("1. Active");
            Console.WriteLine("2. Inactive");

            int choice = ReadInt("Choose status: ");

            while (choice < 1 || choice > 2)
            {
                Console.WriteLine("Invalid choice.");
                choice = ReadInt("Choose status: ");
            }

            return (AccountStatus)choice;
        }

        // Menu functions implementations
        static void AddCustomer(AppDbContext context)
        {
            Console.Clear();
            Console.WriteLine("=== Add New Customer ===");

            string fullName = ReadRequiredString("Full Name: ");
            string nationalId = ReadRequiredString("National ID: ");
            DateTime dob = ReadDate("Date of Birth yyyy-mm-dd: ");
            string email = ReadRequiredString("Email: ");
            string phone = ReadRequiredString("Phone: ");
            string address = ReadRequiredString("Address: ");

            string customerType = ReadCustomerType().ToString();

            Customer customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dob,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = customerType
            };

            context.Customers.Add(customer);
            context.SaveChanges();

            FriendlyPause("Customer added successfully.");
        }

        static void OpenAccount(AppDbContext context)
        {
            Console.Clear();
            Console.WriteLine("=== Open New Account ===");

            string accountNumber = ReadRequiredString("Account Number: ");
            string accountType = ReadAccountType().ToString();
            string branchCode = ReadRequiredString("Branch Code: ");
            int customerId = ReadInt("Customer Id: ");
            string ownershipRole = ReadOwnershipType().ToString();

            Branch branch = context.Branches.FirstOrDefault(b => b.Code == branchCode);
            if (branch == null)
            {
                FriendlyPause("Branch does not exist.");
                return;
            }

            Customer customer = context.Customers.FirstOrDefault(c => c.Id == customerId);
            if (customer == null)
            {
                FriendlyPause("Customer does not exist.");
                return;
            }

            bool accountExists = context.Accounts.Any(a => a.AccountNumber == accountNumber);
            if (accountExists)
            {
                FriendlyPause("Account number already exists.");
                return;
            }

            Account account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                CurrentBalance = 0,
                OpeningDate = DateTime.Now,
                BranchCode = branchCode
            };

            CustomersAccounts customerAccount = new CustomersAccounts
            {
                AccountNumber = accountNumber,
                CustomerId = customerId,
                OwnershipType = ownershipRole,
                OwnershipStartDate = DateTime.Now,
                AccountStatus = "Active"
            };

            context.Accounts.Add(account);
            context.CustomersAccounts.Add(customerAccount);
            context.SaveChanges();

            FriendlyPause("Account opened successfully.");
        }

        static void UpdateAccountStatus(AppDbContext context)
        {
            Console.Clear();
            Console.WriteLine("=== Update Account Status ===");

            string accountNumber = ReadRequiredString("Account Number: ");
            int customerId = ReadInt("Customer Id: ");

            CustomersAccounts customerAccount = context.CustomersAccounts
                .FirstOrDefault(ca =>
                    ca.AccountNumber == accountNumber &&
                    ca.CustomerId == customerId);

            if (customerAccount == null)
            {
                FriendlyPause("This account is not connected to this customer.");
                return;
            }

            Console.WriteLine($"Current Status: {customerAccount.AccountStatus}");
            customerAccount.AccountStatus = ReadAccountStatus().ToString();

            context.SaveChanges();

            FriendlyPause($"Account status updated to {customerAccount.AccountStatus}.");
        }

        static void RemoveAccountFromCustomer(AppDbContext context)
        {
            Console.Clear();
            Console.WriteLine("=== Remove Account From Customer ===");

            string accountNumber = ReadRequiredString("Account Number: ");
            int customerId = ReadInt("Customer Id: ");

            CustomersAccounts customerAccount = context.CustomersAccounts
                .FirstOrDefault(ca =>
                    ca.AccountNumber == accountNumber &&
                    ca.CustomerId == customerId);

            if (customerAccount == null)
            {
                FriendlyPause("This account is not connected to this customer.");
                return;
            }

            context.CustomersAccounts.Remove(customerAccount);
            context.SaveChanges();

            FriendlyPause("Account removed from customer successfully.");
        }

        static void ListCustomersWithAccounts(AppDbContext context)
        {
            Console.Clear();
            Console.WriteLine("=== Customers With Accounts ===");

            var customers = context.Customers
                .Include(c => c._CustomersAccounts)
                .ThenInclude(ca => ca.Account)
                .ToList();

            foreach (var customer in customers)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine($"Customer Id: {customer.Id}");
                Console.WriteLine($"Name       : {customer.FullName}");
                Console.WriteLine($"Type       : {customer.CustomerType}");
                Console.WriteLine($"Email      : {customer.Email}");
                Console.WriteLine("Accounts:");

                if (customer._CustomersAccounts.Count == 0)
                {
                    Console.WriteLine("  No accounts.");
                }
                else
                {
                    foreach (var ca in customer._CustomersAccounts)
                    {
                        Console.WriteLine(
                            $"  Account: {ca.Account.AccountNumber} | " +
                            $"Type: {ca.Account.AccountType} | " +
                            $"Balance: {ca.Account.CurrentBalance} | " +
                            $"Ownership: {ca.OwnershipType} | " +
                            $"Status: {ca.AccountStatus}"
                        );
                    }
                }
            }

            FriendlyPause("");
        }
    }
}
