using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.Models
{
    internal class Expense
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public decimal Amount { get; set; }
        public string Category { get; set; } = "";
        public DateTime Date { get; set; }

        public Expense() { } // For json file

        public Expense(int id, string title, decimal amount, string category, DateTime date)
        {
            Id = id;
            Title = title;
            Amount = amount;
            Category = category;
            Date = date;
        }

        public override string ToString()
        {
            return $"{Id} | {Title} | {Amount:C} | {Category} | {Date:d}";
        }
    }
}
