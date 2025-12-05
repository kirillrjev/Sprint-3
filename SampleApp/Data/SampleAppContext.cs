public class SampleAppContext : DbContext
{
    public DbSet<User> Users { get; set; }

    public SampleAppContext(DbContextOptions<SampleAppContext> opt) : base(opt)
    {

    }

}