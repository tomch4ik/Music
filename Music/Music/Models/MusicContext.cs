using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Music.Models
{
    public class MusicContext : DbContext
    {
        public MusicContext(DbContextOptions<MusicContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Song> Songs { get; set; }
        public DbSet<RegistrationRequest> RegistrationRequests { get; set; }
    }
}
