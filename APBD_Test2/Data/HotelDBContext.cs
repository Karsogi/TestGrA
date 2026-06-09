using APBD_Test2.Entities;

namespace APBD_Test2.Data;

using Microsoft.EntityFrameworkCore;

public class HotelDbContext : DbContext
{
    public HotelDbContext(
        DbContextOptions<HotelDbContext> options)
        : base(options)
    {
    }

    public DbSet<Room> Rooms => Set<Room>();

    public DbSet<Guest> Guests => Set<Guest>();

    public DbSet<Reservation> Reservations => Set<Reservation>();

    public DbSet<Service> Services => Set<Service>();

    public DbSet<ReservationService> ReservationServices => Set<ReservationService>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReservationService>()
            .HasKey(rs => new
            {
                rs.ReservationId,
                rs.ServiceId
            });
    }
}