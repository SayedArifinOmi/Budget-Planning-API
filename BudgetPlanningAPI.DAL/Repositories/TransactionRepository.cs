using BudgetPlanningAPI.DAL.Interfaces;
using BudgetPlanningAPI.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BudgetPlanningAPI.DAL.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly BudgetContext context = new BudgetContext();

        public IEnumerable<Transaction> GetAll() => context.Transactions.ToList();

        public Transaction GetById(int id) => context.Transactions.Find(id);

        public void Add(Transaction transaction)
        {
            context.Transactions.Add(transaction);
            context.SaveChanges();
        }

        public void Update(Transaction transaction)
        {
            context.Entry(transaction).State = EntityState.Modified;
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = context.Transactions.Find(id);
            if (entity != null)
            {
                context.Transactions.Remove(entity);
                context.SaveChanges();
            }
        }
        public IEnumerable<dynamic> GetMonthlySummary()
        {
            return context.Transactions
                .GroupBy(t => new { t.Type, Month = t.Date.Month, Year = t.Date.Year })
                .Select(g => new
                {
                    g.Key.Type,
                    g.Key.Month,
                    g.Key.Year,
                    TotalAmount = g.Sum(t => t.Amount)
                }).ToList();
        }

        public IEnumerable<dynamic> GetCategoryWiseSummary()
        {
            return context.Transactions
                .GroupBy(t => t.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    TotalAmount = g.Sum(t => t.Amount)
                }).ToList();
        }
        public IEnumerable<dynamic> GetSummaryByDateRange(DateTime start, DateTime end)
        {
            return context.Transactions
                .Where(t => t.Date >= start && t.Date <= end)
                .GroupBy(t => t.Date.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    TotalIncome = g.Where(t => t.Type == "Income").Sum(t => t.Amount),
                    TotalExpense = g.Where(t => t.Type == "Expense").Sum(t => t.Amount)
                })
                .ToList<dynamic>();
        }


    }

}
