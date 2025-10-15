using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Anamaria_Falcusan_lab2.Models;

namespace Anamaria_Falcusan_lab2.Data
{
    public class Anamaria_Falcusan_lab2Context : DbContext
    {
        public Anamaria_Falcusan_lab2Context (DbContextOptions<Anamaria_Falcusan_lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Anamaria_Falcusan_lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Anamaria_Falcusan_lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Anamaria_Falcusan_lab2.Models.Author> Authors { get; set; } = default!;
    }
}
