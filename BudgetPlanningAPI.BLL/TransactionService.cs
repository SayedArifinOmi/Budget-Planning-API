using BudgetPlanningAPI.DAL.Interfaces;
using BudgetPlanningAPI.DAL.Models;
using BudgetPlanningAPI.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BudgetPlanningAPI.BLL
{
    public class TransactionService
    {
        private readonly ITransactionRepository _repo;

        public TransactionService()
        {
            _repo = new TransactionRepository(); 
        }

        public IEnumerable<Transaction> GetAll() => _repo.GetAll();
        public Transaction Get(int id) => _repo.GetById(id);
        public void Add(Transaction t) => _repo.Add(t);
        public void Update(Transaction t) => _repo.Update(t);
        public void Delete(int id) => _repo.Delete(id);


        public IEnumerable<dynamic> GetMonthlySummary()
        {
            return (_repo as TransactionRepository)?.GetMonthlySummary();
        }

        //  Category summary
        public IEnumerable<dynamic> GetCategoryWiseSummary()
        {
            return (_repo as TransactionRepository)?.GetCategoryWiseSummary();
        }

        // Custom date range
        public IEnumerable<dynamic> GetSummaryByDateRange(DateTime start, DateTime end)
        {
            return (_repo as TransactionRepository)?.GetSummaryByDateRange(start, end);
        }

    }
}
