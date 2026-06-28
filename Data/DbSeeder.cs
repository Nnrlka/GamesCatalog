namespace GamesCatalog.Data
{
    public static class DbSeeder
    {
        public static void Initialize(GamesDbContext context)
        {
            context.Database.EnsureCreated();
        }
    }
}