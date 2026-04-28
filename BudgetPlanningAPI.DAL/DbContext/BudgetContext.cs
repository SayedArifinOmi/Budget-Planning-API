using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BudgetPlanningAPI.DAL.Models;
using System.Data.Entity;

    public class BudgetContext : DbContext
    {
        public BudgetContext() : base("name=BudgetDb") { }

        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<UploadedFile> UploadedFiles { get; set; }

}

