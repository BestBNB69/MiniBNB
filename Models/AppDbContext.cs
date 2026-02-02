using Microsoft.EntityFrameworkCore;
using MiniBNB.Models;

namespace Models.AppDbContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Users> Users => Set<Users>();
        public DbSet<Roles> Roles => Set<Roles>();
        public DbSet<UserRoles> UserRoles => Set<UserRoles>();
        public DbSet<RefreshJWT> RefreshJWTs => Set<RefreshJWT>();
        public DbSet<Listings> Listings => Set<Listings>();
        public DbSet<Cohosts> Cohosts => Set<Cohosts>();
        public DbSet<Bookings> Bookings => Set<Bookings>();
        public DbSet<Conversation> Conversations => Set<Conversation>();
        public DbSet<Messages> Messages => Set<Messages>();
        public DbSet<ListingImages> ListingImages => Set<ListingImages>();

        //  NEW
        public DbSet<Comments> Comments => Set<Comments>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            /* =======================
               USERS
               ======================= */
            modelBuilder.Entity<Users>(entity =>
            {
                entity.ToTable("Users");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.EmailAddress)
                      .IsRequired()
                      .HasMaxLength(255);

                entity.HasIndex(e => e.EmailAddress)
                      .IsUnique();

                entity.Property(e => e.PasswordHash)
                      .IsRequired()
                      .HasMaxLength(255);

                //  FIXED
                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            /* =======================
               ROLES
               ======================= */
            modelBuilder.Entity<Roles>(entity =>
            {
                entity.ToTable("Roles");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.HasIndex(e => e.Name)
                      .IsUnique();
            });

            /* =======================
               USER ROLES
               ======================= */
            modelBuilder.Entity<UserRoles>(entity =>
            {
                entity.ToTable("UserRoles");

                entity.HasKey(e => new { e.UserId, e.RoleId });

                entity.HasOne(e => e.User)
                      .WithMany(u => u.UserRoles)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Role)
                      .WithMany(r => r.UserRoles)
                      .HasForeignKey(e => e.RoleId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            /* =======================
               REFRESH JWT
               ======================= */
            modelBuilder.Entity<RefreshJWT>(entity =>
            {
                entity.ToTable("RefreshJWT");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.TokenHash)
                      .IsRequired()
                      .HasMaxLength(255);

                // FIXED
                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasOne(e => e.User)
                      .WithMany(u => u.RefreshTokens)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.TokenHash);
            });

            /* =======================
               LISTINGS
               ======================= */
            modelBuilder.Entity<Listings>(entity =>
            {
                entity.ToTable("Listings");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(e => e.City)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(e => e.LocationTags)
                      .HasMaxLength(10);

                entity.Property(e => e.Country)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(e => e.PostalCode)
                      .HasMaxLength(6);

                entity.Property(e => e.Price)
                      .HasColumnType("decimal(10,2)");

                entity.Property(e => e.Available)
                      .HasDefaultValue(true);

                //  FIXED
                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasOne(e => e.HostUser)
                      .WithMany(u => u.Listings)
                      .HasForeignKey(e => e.Host)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(e => e.Images)
                      .WithOne(i => i.Listing)
                      .HasForeignKey(i => i.ListingId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            /* =======================
               COHOSTS
               ======================= */
            modelBuilder.Entity<Cohosts>(entity =>
            {
                entity.ToTable("Cohosts");

                entity.HasKey(e => e.Id);

                entity.HasIndex(e => new { e.HostId, e.UserId })
                      .IsUnique();

                entity.HasOne(e => e.Host)
                      .WithMany()
                      .HasForeignKey(e => e.HostId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.User)
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            /* =======================
               BOOKINGS
               ======================= */
            modelBuilder.Entity<Bookings>(entity =>
            {
                entity.ToTable("Bookings");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Status)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.HasOne(e => e.Listing)
                      .WithMany(l => l.Bookings)
                      .HasForeignKey(e => e.ListingId);

                entity.HasOne(e => e.User)
                      .WithMany(u => u.Bookings)
                      .HasForeignKey(e => e.UserId);
            });

            /* =======================
               CONVERSATIONS
               ======================= */
            modelBuilder.Entity<Conversation>(entity =>
            {
                entity.ToTable("Conversations");

                entity.HasKey(e => e.Id);

                entity.HasOne(e => e.Listing)
                      .WithMany(l => l.Conversations)
                      .HasForeignKey(e => e.ListingId);
            });

            /* =======================
               MESSAGES
               ======================= */
            modelBuilder.Entity<Messages>(entity =>
            {
                entity.ToTable("Messages");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Content)
                      .IsRequired();

                //  FIXED
                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasOne(e => e.Conversation)
                      .WithMany(c => c.Messages)
                      .HasForeignKey(e => e.ConversationId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.User)
                      .WithMany(u => u.Messages)
                      .HasForeignKey(e => e.UserId);
            });

            /* =======================
               LISTING IMAGES
               ======================= */
            modelBuilder.Entity<ListingImages>(entity =>
            {
                entity.ToTable("ListingImages");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.ImageUrl)
                      .IsRequired();

                entity.HasOne(e => e.Listing)
                      .WithMany(l => l.Images)
                      .HasForeignKey(e => e.ListingId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            /* =======================
               COMMENTS
               ======================= */
            modelBuilder.Entity<Comments>(entity =>
            {
                entity.ToTable("Comments");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Content)
                      .IsRequired();

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasOne(e => e.User)
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Listing)
                      .WithMany()
                      .HasForeignKey(e => e.ListingId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.ParentComment)
                      .WithMany(c => c.Replies)
                      .HasForeignKey(e => e.ParentCommentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
