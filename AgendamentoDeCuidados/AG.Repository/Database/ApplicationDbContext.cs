using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AG.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace AG.Repository.Database
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Agendamento> Agendamentos {get;set;}

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Agendamento>()
                .Property(a => a.TipoServico)
                .HasConversion<string>(); //Salva o enum como string no banco
            
            modelBuilder.HasDefaultSchema("agendamentos_db");
            modelBuilder.Entity<Agendamento>().ToTable("Agendamentos", "agendamentos_db");
            modelBuilder.HasAnnotation("SqlServer:CreateSchema", "agendamentos_db");
        }
    }
}