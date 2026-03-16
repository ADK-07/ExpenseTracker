using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ExpenseTracker.Models;


namespace ExpenseTracker.Services
{
    internal class FileServices
    {
        private readonly string _filePath = "Data/expenses.json";

        public List<Expense> LoadExpense()
        {
            if (!File.Exists(_filePath))
                return new List<Expense>();
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Expense>>(json) ?? new List<Expense>();
        }

        public void SaveExpense(List<Expense> expenses)
        {
            Directory.CreateDirectory("Data");

            var option = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            var json = JsonSerializer.Serialize(expenses, option);
            File.WriteAllText(_filePath, json);

        }
    }
}
