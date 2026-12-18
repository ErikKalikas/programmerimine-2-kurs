using Automaatne_andmebaasi_loomine;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Automaatne_andmebaasi_loomine
{
    public class ToodedContext : DbContext
    {
        public DbSet<Toode> Toodetabel { get; set; }
        public DbSet<Kategooria> Kategooriatabel { get; set; }
        public DbSet<Kasutaja> Kasutajad { get; set; }
        public DbSet<Tellimus> Tellimused { get; set; }
        public DbSet<TellimuseRida> TellimuseRead { get; set; }
        public DbSet<Lemmik> Lemmikud { get; set; }
        public DbSet<LogiKirje> Logid { get; set; }
        public DbSet<PoeSeaded> Seaded { get; set; }

        public ToodedContext() { }

        public ToodedContext(DbContextOptions<ToodedContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured) return;

            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=Tooded_DB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Kategooria>().ToTable("Kategooriatabel");
            modelBuilder.Entity<Toode>().ToTable("Toodetabel");

            // Algsed kategooriad lisatakse HasData kaudu (migratsioon lisab need andmebaasi)
            modelBuilder.Entity<Kategooria>().HasData(
                new Kategooria { Id = 1, Kategooria_nimetus = "Joogid", Kirjeldus = "Erinevad joogid" },
                new Kategooria { Id = 2, Kategooria_nimetus = "Toit", Kirjeldus = "Toiduained" },
                new Kategooria { Id = 3, Kategooria_nimetus = "Muu", Kirjeldus = "Muud tooted" });
        }
    }
}
