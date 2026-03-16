using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using ExpenseTracker.Models;
using ExpenseTracker.Services;

namespace ExpenseTracker.Services
{
    internal class ExpenseServices
    {
        private List<Expense> _expense;
        private FileServices _fileService;
        private int _nextId;

        public ExpenseServices()
        {
            _fileService = new FileServices();
            _expense = _fileService.LoadExpense();
            _nextId = _expense.Any() ? _expense.Max(e => e.Id) + 1 : 1;
        }

        public void AddExpense(string title, decimal amount, string category, DateTime date)
        {
            if ( amount < 0)
            {
                throw new ArgumentException("Amount must be positive");
            }
            var expense = new Expense(_nextId++, title, amount, category, date);
            _expense.Add(expense);
            _fileService.SaveExpense(_expense);
        }

        public List<Expense> GetAllExpense()
        {
            return _expense;
        }

        public bool DeleteExpense(int id)
        {
            var expense = _expense.FirstOrDefault(e => e.Id == id);
            if (expense != null)
            {
                _expense.Remove(expense);
                _fileService.SaveExpense(_expense);
                return true;
            }
            else { return false; }
        }

        public decimal GetTotalExpense()
        {
            return _expense.Sum(e => e.Amount);
        }

        public decimal GetMonthyExpense(int year , int month )
        {
            return _expense.Where(e => e.Date.Year == year && e.Date.Month == month).Sum(e => e.Amount);
        }

        public Dictionary<String, decimal> GetCategoryReport()
        {
            return _expense.GroupBy(e => e.Category).ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));
        }
    }
}
