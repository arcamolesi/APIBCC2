using Microsoft.EntityFrameworkCore;

namespace APIBCC2
{
    public class Contexto: DbContext    
    {
       public Contexto(DbContextOptions<Contexto> options) : base(options) 
       {

        }
        public DbSet<Produto> Produtos { get; set; }
       
    }
}
