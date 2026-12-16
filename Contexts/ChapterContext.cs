using Chapther.WebApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Options;

namespace Chapther.WebApi.Contexts
{
    public class ChaptherContext : DbContext
    {
        public ChaptherContext()
        {
        }
        public ChaptherContext(DbContextOptions<ChaptherContext> options) : base(options)
        {
            
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Essa string de conexão foi depende da SUA máquina.
optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS01" 
                        + "Database=Chapter;Trusted_Connection=True");
                
                // Exemplo 1 de string de conexão:
                // User ID=sa;Password=admin;Server=localhost;Database=Chapter;-
                // + Trusted_Connection=False;
                // Exemplo 2 de string de conexão:
                //Server=localhost\\SQLEXPRESS;Database=Chapter;Trusted_Connection=True;
            }
        }
        public DbSet<Livro> Livros {get; set;}
    }
}