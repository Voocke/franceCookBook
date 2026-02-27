using france.Models;
using Microsoft.EntityFrameworkCore;

namespace france.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users {  get; set; }
        public DbSet<Role> Roles { get; set; }

        public DbSet<Authors> Authors { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<CookingSteps> CookingSteps { get; set; }
        public DbSet<Ingredients> Ingredients { get; set; }
        public DbSet<RecipeImages> RecipeImages { get; set; }
        public DbSet<RecipeIngredients> RecipeIngredients { get; set; }
        public DbSet<Recipes> Recipes { get; set; }
        public DbSet<RecipeTags> RecipeTags { get; set; }
        public DbSet<Reviews> Reviews { get; set; }
        
    }
}
