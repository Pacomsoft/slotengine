namespace SlotEngine.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
public class SlotEngineDbContext : DbContext
{
    public SlotEngineDbContext(DbContextOptions<SlotEngineDbContext> options)
        : base(options)
    {

    }
}