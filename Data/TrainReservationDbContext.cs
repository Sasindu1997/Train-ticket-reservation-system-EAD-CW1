using Microsoft.EntityFrameworkCore;
using TrainTicketReservation.Models;

namespace TrainTicketReservation.Data
{
    public class TrainReservationDbContext : DbContext
    {
        public TrainReservationDbContext(DbContextOptions<TrainReservationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TrainSchedule> TrainSchedules { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<SpecialRequest> SpecialRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // TrainSchedule configuration
            modelBuilder.Entity<TrainSchedule>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.TrainName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Origin)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Destination)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.BasePrice)
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();

                entity.Property(e => e.OperatingDays)
                    .HasConversion(
                        v => string.Join(",", v.Select(d => (int)d)),
                        v => v.Split(',', StringSplitOptions.RemoveEmptyEntries)
                              .Select(s => (DayOfWeek)int.Parse(s)).ToList()
                    )
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.RowVersion)
                    .IsRowVersion();

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .ValueGeneratedOnAddOrUpdate();

                entity.HasIndex(e => new { e.Origin, e.Destination })
                    .HasDatabaseName("idx_route");

                entity.ToTable(t => t.HasCheckConstraint("CK_TrainSchedule_TotalSeats", "TotalSeats BETWEEN 1 AND 2000"));
            });

            // Booking configuration
            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.PassengerName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.PricePaid)
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();

                entity.Property(e => e.SpecialRequestNotes)
                    .HasMaxLength(500);

                entity.Property(e => e.RowVersion)
                    .IsRowVersion();

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .ValueGeneratedOnAddOrUpdate();

                entity.HasOne(e => e.TrainSchedule)
                    .WithMany(s => s.Bookings)
                    .HasForeignKey(e => e.TrainScheduleId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();

                entity.HasIndex(e => new { e.TrainScheduleId, e.TravelDate, e.Status })
                    .HasDatabaseName("idx_schedule_date");

                entity.HasIndex(e => e.PassengerName)
                    .HasDatabaseName("idx_passenger");

                entity.ToTable(t => t.HasCheckConstraint("CK_Booking_SeatsBooked", "SeatsBooked BETWEEN 1 AND 10"));
            });

            // SpecialRequest configuration
            modelBuilder.Entity<SpecialRequest>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Details)
                    .IsRequired()
                    .HasMaxLength(1000);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .ValueGeneratedOnAddOrUpdate();

                entity.HasOne(e => e.Booking)
                    .WithMany(b => b.SpecialRequests)
                    .HasForeignKey(e => e.BookingId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                entity.HasIndex(e => e.BookingId)
                    .HasDatabaseName("idx_booking");
            });
        }
    }
}
