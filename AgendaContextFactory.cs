using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Atividade_16._09.Context; // ajuste para seu namespace

public class AgendaContextFactory : IDesignTimeDbContextFactory<AgendaContext>
{
    public AgendaContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AgendaContext>();



        optionsBuilder.UseSqlServer("Server=UO624LBM4079866\\SQLEXPRESS;Database=MinhaAgendaDb;Trusted_Connection=True;TrustServerCertificate=True;");


        return new AgendaContext(optionsBuilder.Options);
    }
}