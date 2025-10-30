using DonationWebPortalFresh.Models;
using Microsoft.EntityFrameworkCore;

namespace DonationWebPortalFresh.Data
{
    public class DonationDbContext : DbContext
    {
        public DonationDbContext(DbContextOptions<DonationDbContext> options) 
            : base(options)
        {
        }

        public DbSet<Donor> Donors { get; set; }
    }
}
