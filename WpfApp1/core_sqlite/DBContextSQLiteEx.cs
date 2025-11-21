using Microsoft.EntityFrameworkCore;
using WpfApp1.core_sqlite.Models;

namespace WpfApp1.core_sqlite
{
    public class DBContextSQLiteEx : DbContext
    {
        private const string _stringConnectionSQLite = "Data Source = dataBase.db";
        public DBContextSQLiteEx()
        {
            this.Database.EnsureCreated();
            SQLitePCL.Batteries.Init();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlite(_stringConnectionSQLite);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
                .Entity<PersonModel>(model =>
                {
                    model.HasKey(person => person.Id);
                    var adminPerson = PersonModel.Create(
                        "AdminFNAME",
                        "AdminLNAME",
                        "admin",
                        "Admin2303@gmail.com",
                        "admin123");
                    model.HasData(adminPerson);
                });
        }
        public DbSet<PersonModel> Persons { get; set; }

    }
}
