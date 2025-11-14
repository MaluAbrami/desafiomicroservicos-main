using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DesafioApi.Models;
using Microsoft.EntityFrameworkCore;
using PetService.Models;

namespace DesafioApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Raca> Racas {get;set;}
        public DbSet<Pet> Pets {get;set;}

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pet>()
                .HasOne(p => p.Raca)
                .WithMany(r => r.Pets)
                .HasForeignKey(p => p.RacaId);

            modelBuilder.HasDefaultSchema("pet_service");
            modelBuilder.HasAnnotation("SqlServer:CreateSchema", "pet_service");
        }
    }
}