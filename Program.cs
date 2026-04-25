using G_NET_35_EF_4.Models;

namespace G_NET_35_EF_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Seed Two tables with initial Data
            // I ihave added the next two object manually to the database using SQL Server Management Studio.
            Manager initialManager = new Manager
            {
                FullName = "Ahmed Ali",
                Email = "ahmed@test.com",
                PhoneNumber = "01000000000",
                HireDate = new DateTime(2020, 1, 1)
            };

            Branch initialBranch = new Branch
            {
                Code = "B001",
                Name = "Main Branch",
                Address = "Cairo",
                PhoneNumber = "0222222222",
                ManagerId = 1
            };
            #endregion

            Menu.displayMenu();
        }
    }
}
