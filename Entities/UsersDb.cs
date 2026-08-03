using Microsoft.EntityFrameworkCore;

public class UsersDb : DbContext
{
    public UsersDb(DbContextOptions<UsersDb> options)
        : base(options) { }

    public DbSet<User> Users => Set<User>();
}