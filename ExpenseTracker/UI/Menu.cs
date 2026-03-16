using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using ExpenseTracker.Services;

namespace ExpenseTracker.UI
{
    public class Menu
    {
        private ExpenseServices _expenseService;
        public Menu()
        {
            _expenseService = new ExpenseServices();
        }

        public void Show()
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("-----------Expense Tracker-------------");
                Console.WriteLine("1. Add Expense.");
                Console.WriteLine("2. View All Expenses.");
                Console.WriteLine("3. Delete Expense.");
                Console.WriteLine("4. View Total Expense.");
                Console.WriteLine("5. View Monthly Report");
                Console.WriteLine("6. View Category Report");
                Console.WriteLine("7. Exit.");
                Console.Write("Select an option: ");
                if (!int.TryParse(Console.ReadLine(), out int option)) 
                    throw new Exception("Invalid option.");

                switch (option)
                {
                    case 1: AddExpense(); break;
                    case 2: ViewAllExpenses(); break;
                    case 3: DeleteExpense(); break;
                    case 4: ViewTotalExpense(); break;
                    case 5: ViewMonthlyReport(); break;
                    case 6: ViewCategoryReport(); break;
                    case 7: return;
                    default: Console.WriteLine("Invalid operation."); Pause(); break;
                } 

            }

        }

        private void AddExpense()
        {
            try
            {
                Console.Write("Enter title: ");
                string title = Console.ReadLine() ?? "";

                Console.Write("Enter amount: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
                    throw new Exception("Invalid amount.");

                Console.Write("Enter category: ");
                string category = Console.ReadLine() ?? "";

                Console.WriteLine("Date (yyyy-mm-dd): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
                    throw new Exception("Invalid Date.");

                _expenseService.AddExpense(title, amount, category, date);

                Console.WriteLine("Expense added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error : {ex.Message}");
            }

            Pause();

        }

        private void ViewAllExpenses()
        {
            var expenses = _expenseService.GetAllExpense();

            Console.WriteLine("\nID    Title           Amount     Category   Date");
            Console.WriteLine("----------------------------------------------------");

            foreach (var expense in expenses)
            {
                Console.WriteLine(expense);
            }
            Pause();
        }

        private void DeleteExpense()
        {
            Console.WriteLine("Enter Expense Id to delete : ");
            if (!int.TryParse(Console.ReadLine(), out int id))
                throw new Exception("Invalid id.");

            bool deleted = _expenseService.DeleteExpense(id);
            Console.WriteLine(deleted ? "Delete successfull ": "Not found. ");
            Pause();
        }

        private void ViewTotalExpense()
        {
            decimal total = _expenseService.GetTotalExpense();
            Console.WriteLine($"Total Expense: {total:C}");
            Pause();
        }

        private void ViewMonthlyReport()
        {
            Console.WriteLine("Enter the year.");
            if (!int.TryParse(Console.ReadLine(), out int year))
                throw new Exception("Invalid Year.");

            Console.WriteLine("Enter the month.");
            if (!int.TryParse(Console.ReadLine(), out int month))
                throw new Exception("Invalid Month.");

            var total = _expenseService.GetMonthyExpense(year, month);
            Console.WriteLine($"Total for {month}/{year} : {total}");

            Pause();
        }

        private void ViewCategoryReport()
        {
            var report = _expenseService.GetCategoryReport();
            foreach (var e in report)
            {
                Console.WriteLine($"{e.Key} : {e.Value:C}");
            }
            Pause();
        }

        private void Pause()
        {
            Console.WriteLine("Press any key.");
            Console.ReadKey();
        }
    }
}
