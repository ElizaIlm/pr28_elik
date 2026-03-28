using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using praktika28.Classes.Database;
using praktika28.Models;

namespace praktika28.Context
{
    public class TasksContext : DbContext
    {
        public DbSet<Tasks> Tasks { get; set; }
        public TasksContext()
        {
            // Создаём подключение
            Database.EnsureCreated();
            Tasks.Load();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Подключаемся к mysql со след. настройками из config
            optionsBuilder.UseMySql(Config.connection, Config.version);
        }
    }
}
