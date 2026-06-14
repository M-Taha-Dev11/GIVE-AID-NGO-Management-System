using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace E_project.Models
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
       : base(options)
        {
        }

        public DbSet<CategoryModel> Categories { get; set; }
        public DbSet<NGOModel> NGOs { get; set; }
        public DbSet<DonationModel> Donations { get; set; }
        public DbSet<QueriesModel> Queries { get; set; }
        public DbSet<GalleryModel> Gallery { get; set; }
        public DbSet<PartnersModel> Partners { get; set; }
        public DbSet<ProgramsModel> Programs { get; set; }

    }
}
