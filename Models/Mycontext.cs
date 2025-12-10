using Microsoft.EntityFrameworkCore;

namespace Todo.Models
{
    public class Mycontext : DbContext
    {
        public DbSet<todo> Todos
            { get; set; }

        public Mycontext(DbContextOptions<Mycontext> options): base(options)
        {
        }
    }
}
