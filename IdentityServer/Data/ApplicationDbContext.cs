using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OpenIddict.EntityFrameworkCore.Models;

namespace IdentityServer.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<OpenIddictEntityFrameworkCoreApplication> openIddictEntityFrameworkCoreApplications { get; set; }
        public DbSet<OpenIddictEntityFrameworkCoreAuthorization> openIddictEntityFrameworkCoreAuthorizations { get; set; }
        public DbSet<OpenIddictEntityFrameworkCoreScope> openIddictEntityFrameworkCoreScopes { get; set; }
        public DbSet<OpenIddictEntityFrameworkCoreToken> openIddictEntityFrameworkCoreTokens { get; set; }
    }
}
