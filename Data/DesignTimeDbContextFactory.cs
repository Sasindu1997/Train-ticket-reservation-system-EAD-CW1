using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TrainTicketReservation.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TrainReservationDbContext>
    {
        public TrainReservationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<TrainReservationDbContext>();

            optionsBuilder.UseMySql(
                "Server=localhost;Database=TrainReservation;User=root;Password=root;Allow User Variables=true;SslMode=none",
                new MySqlServerVersion(new Version(8, 0, 29))
            );

            return new TrainReservationDbContext(optionsBuilder.Options);
        }
    }
}
