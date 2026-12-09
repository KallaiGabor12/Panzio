using Microsoft.EntityFrameworkCore;
using Panzio.Models;

namespace Panzio.Data;

public class HotelDbContext(DbContextOptions<HotelDbContext> options) : DbContext(options)
{
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // RoomType -> Room (1:N)
        modelBuilder.Entity<Room>()
            .HasOne(r => r.RoomType)
            .WithMany(rt => rt.Rooms)
            .HasForeignKey(r => r.RoomTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Room -> Booking (1:N)
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Room)
            .WithMany(r => r.Bookings)
            .HasForeignKey(b => b.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        // Guest -> Booking (1:N)
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Guest)
            .WithMany(g => g.Bookings)
            .HasForeignKey(b => b.GuestId)
            .OnDelete(DeleteBehavior.Restrict);

        // Booking -> Review (1:0..1 — at most one review per booking)
        modelBuilder.Entity<Review>()
            .HasOne(rev => rev.Booking)
            .WithOne(b => b.Review)
            .HasForeignKey<Review>(rev => rev.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Review>()
            .HasIndex(rev => rev.BookingId)
            .IsUnique();

        // Store BookingStatus as string or int (int by default; string is more readable in DB)
        modelBuilder.Entity<Booking>()
            .Property(b => b.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        // Database check constraints
        modelBuilder.Entity<RoomType>(entity =>
        {
            entity.ToTable(t => t.HasCheckConstraint("CK_RoomType_Capacity", "[Capacity] BETWEEN 1 AND 10"));
            entity.ToTable(t => t.HasCheckConstraint("CK_RoomType_PricePerNight", "[PricePerNight] > 0"));
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.ToTable(t => t.HasCheckConstraint("CK_Booking_Dates", "[CheckOut] > [CheckIn]"));
            entity.ToTable(t => t.HasCheckConstraint("CK_Booking_NumberOfGuests", "[NumberOfGuests] >= 1"));
            entity.ToTable(t => t.HasCheckConstraint("CK_Booking_TotalPrice", "[TotalPrice] >= 0"));
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "[Rating] BETWEEN 1 AND 5"));
        });
        
        modelBuilder.Entity<RoomType>(entity =>
        {
            entity.ToTable(t => t.HasCheckConstraint("CK_RoomType_Capacity", "[Capacity] BETWEEN 1 AND 10"));
            entity.ToTable(t => t.HasCheckConstraint("CK_RoomType_PricePerNight", "[PricePerNight] > 0"));
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.ToTable(t => t.HasCheckConstraint("CK_Booking_Dates", "[CheckOut] > [CheckIn]"));
            entity.ToTable(t => t.HasCheckConstraint("CK_Booking_NumberOfGuests", "[NumberOfGuests] >= 1"));
            entity.ToTable(t => t.HasCheckConstraint("CK_Booking_TotalPrice", "[TotalPrice] >= 0"));
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "[Rating] BETWEEN 1 AND 5"));
        });

        // 1. 3 RoomTypes
        modelBuilder.Entity<RoomType>().HasData(
            new RoomType { Id = 1, Name = "Egyágyas", Capacity = 1, PricePerNight = 18000m, Description = "Kényelmes egyágyas szoba utcai vagy udvari kilátással." },
            new RoomType { Id = 2, Name = "Családi", Capacity = 4, PricePerNight = 42000m, Description = "Tágas családi szoba pótágyazási lehetőséggel." },
            new RoomType { Id = 3, Name = "Apartman", Capacity = 6, PricePerNight = 65000m, Description = "Kétlégterű apartman nappalival és teakonyhával." }
        );

        // 2. 8 Rooms
        modelBuilder.Entity<Room>().HasData(
            new Room { Id = 1, Number = "101", Floor = 1, RoomTypeId = 1, IsAvailable = true },
            new Room { Id = 2, Number = "102", Floor = 1, RoomTypeId = 1, IsAvailable = true },
            new Room { Id = 3, Number = "103", Floor = 1, RoomTypeId = 1, IsAvailable = false },
            new Room { Id = 4, Number = "201", Floor = 2, RoomTypeId = 2, IsAvailable = true },
            new Room { Id = 5, Number = "202", Floor = 2, RoomTypeId = 2, IsAvailable = true },
            new Room { Id = 6, Number = "203", Floor = 2, RoomTypeId = 2, IsAvailable = true },
            new Room { Id = 7, Number = "301", Floor = 3, RoomTypeId = 3, IsAvailable = true },
            new Room { Id = 8, Number = "302", Floor = 3, RoomTypeId = 3, IsAvailable = true }
        );

        // 3. 5 Guests
        modelBuilder.Entity<Guest>().HasData(
            new Guest { Id = 1, Name = "Kovács Anna", Email = "anna.kovacs@example.hu", Phone = "+36 30 111 2233", RegisteredAt = new DateTime(2026, 9, 1, 10, 0, 0, DateTimeKind.Utc) },
            new Guest { Id = 2, Name = "Nagy Péter", Email = "peter.nagy@example.hu", Phone = "+36 20 222 3344", RegisteredAt = new DateTime(2026, 9, 10, 12, 30, 0, DateTimeKind.Utc) },
            new Guest { Id = 3, Name = "Szabó Eszter", Email = "eszter.szabo@example.hu", Phone = null, RegisteredAt = new DateTime(2026, 9, 15, 14, 15, 0, DateTimeKind.Utc) },
            new Guest { Id = 4, Name = "Tóth Gábor", Email = "gabor.toth@example.hu", Phone = "+36 70 444 5566", RegisteredAt = new DateTime(2026, 9, 25, 9, 45, 0, DateTimeKind.Utc) },
            new Guest { Id = 5, Name = "Varga Júlia", Email = "julia.varga@example.hu", Phone = "+36 30 777 8899", RegisteredAt = new DateTime(2026, 10, 1, 16, 0, 0, DateTimeKind.Utc) }
        );

        // 4. 10 Bookings across different statuses
        modelBuilder.Entity<Booking>().HasData(
            new Booking { Id = 1, GuestId = 1, RoomId = 1, CheckIn = new DateOnly(2026, 10, 1), CheckOut = new DateOnly(2026, 10, 4), NumberOfGuests = 1, Status = BookingStatus.CheckedOut, TotalPrice = 54000m, CreatedAt = new DateTime(2026, 9, 20, 8, 0, 0, DateTimeKind.Utc) },
            new Booking { Id = 2, GuestId = 2, RoomId = 4, CheckIn = new DateOnly(2026, 10, 10), CheckOut = new DateOnly(2026, 10, 13), NumberOfGuests = 3, Status = BookingStatus.CheckedOut, TotalPrice = 126000m, CreatedAt = new DateTime(2026, 9, 28, 11, 20, 0, DateTimeKind.Utc) },
            new Booking { Id = 3, GuestId = 3, RoomId = 7, CheckIn = new DateOnly(2026, 11, 2), CheckOut = new DateOnly(2026, 11, 5), NumberOfGuests = 4, Status = BookingStatus.CheckedOut, TotalPrice = 195000m, CreatedAt = new DateTime(2026, 10, 15, 15, 0, 0, DateTimeKind.Utc) },
            new Booking { Id = 4, GuestId = 4, RoomId = 2, CheckIn = new DateOnly(2026, 11, 15), CheckOut = new DateOnly(2026, 11, 17), NumberOfGuests = 1, Status = BookingStatus.Cancelled, TotalPrice = 0m, CreatedAt = new DateTime(2026, 11, 1, 9, 10, 0, DateTimeKind.Utc) },
            new Booking { Id = 5, GuestId = 5, RoomId = 5, CheckIn = new DateOnly(2026, 12, 8), CheckOut = new DateOnly(2026, 12, 11), NumberOfGuests = 4, Status = BookingStatus.CheckedIn, TotalPrice = 126000m, CreatedAt = new DateTime(2026, 11, 20, 13, 40, 0, DateTimeKind.Utc) },
            new Booking { Id = 6, GuestId = 1, RoomId = 8, CheckIn = new DateOnly(2026, 12, 9), CheckOut = new DateOnly(2026, 12, 12), NumberOfGuests = 5, Status = BookingStatus.CheckedIn, TotalPrice = 195000m, CreatedAt = new DateTime(2026, 11, 25, 17, 5, 0, DateTimeKind.Utc) },
            new Booking { Id = 7, GuestId = 2, RoomId = 1, CheckIn = new DateOnly(2026, 12, 15), CheckOut = new DateOnly(2026, 12, 18), NumberOfGuests = 1, Status = BookingStatus.Confirmed, TotalPrice = 54000m, CreatedAt = new DateTime(2026, 12, 1, 10, 30, 0, DateTimeKind.Utc) },
            new Booking { Id = 8, GuestId = 3, RoomId = 4, CheckIn = new DateOnly(2026, 12, 20), CheckOut = new DateOnly(2026, 12, 23), NumberOfGuests = 2, Status = BookingStatus.Confirmed, TotalPrice = 126000m, CreatedAt = new DateTime(2026, 12, 2, 14, 0, 0, DateTimeKind.Utc) },
            new Booking { Id = 9, GuestId = 4, RoomId = 6, CheckIn = new DateOnly(2026, 12, 27), CheckOut = new DateOnly(2026, 12, 30), NumberOfGuests = 4, Status = BookingStatus.Pending, TotalPrice = 126000m, CreatedAt = new DateTime(2026, 12, 5, 16, 45, 0, DateTimeKind.Utc) },
            new Booking { Id = 10, GuestId = 5, RoomId = 7, CheckIn = new DateOnly(2027, 1, 2), CheckOut = new DateOnly(2027, 1, 5), NumberOfGuests = 6, Status = BookingStatus.Pending, TotalPrice = 195000m, CreatedAt = new DateTime(2026, 12, 7, 18, 15, 0, DateTimeKind.Utc) }
        );

        // 5. 4 Reviews
        modelBuilder.Entity<Review>().HasData(
            new Review { Id = 1, BookingId = 1, Rating = 5, Comment = "Tiszta, csendes szoba, kiváló ár-érték arány.", CreatedAt = new DateTime(2026, 10, 5, 10, 0, 0, DateTimeKind.Utc) },
            new Review { Id = 2, BookingId = 2, Rating = 4, Comment = "Kényelmes volt a családnak, bőséges reggeli.", CreatedAt = new DateTime(2026, 10, 14, 11, 0, 0, DateTimeKind.Utc) },
            new Review { Id = 3, BookingId = 3, Rating = 5, Comment = "Hatalmas apartman, nagyon segítőkész személyzet.", CreatedAt = new DateTime(2026, 11, 6, 9, 30, 0, DateTimeKind.Utc) },
            new Review { Id = 4, BookingId = 4, Rating = 3, Comment = "Lemondás után gyors ügyintézés.", CreatedAt = new DateTime(2026, 11, 18, 15, 20, 0, DateTimeKind.Utc) }
        );
    }
}