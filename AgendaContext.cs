using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using atividade.Models;
using Microsoft.EntityFrameworkCore;

namespace Atividade_16._09.Context
{
    public class AgendaContext: DbContext
    {
        public AgendaContext(DbContextOptions<AgendaContext> options)
            : base(options)
        {
        }

        public DbSet<Contato> Contatos{ get; set; }
    }
}