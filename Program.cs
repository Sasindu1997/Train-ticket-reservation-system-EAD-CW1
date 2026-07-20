using Microsoft.EntityFrameworkCore;
using TrainTicketReservation.Data;
using TrainTicketReservation.Models;
using TrainTicketReservation.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Configure MySQL
builder.Services.AddDbContext<TrainReservationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 0))
    ));

builder.Services.AddMemoryCache();

builder.Services.AddScoped<IScheduleService, ScheduleService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<ISpecialRequestService, SpecialRequestService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IPredictionService, PredictionService>();

var app = builder.Build();

// Initialize database and seed data
await InitializeDatabaseAsync(app);

async Task InitializeDatabaseAsync(WebApplication application)
{
    using var scope = application.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<TrainReservationDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        var canConnect = await context.Database.CanConnectAsync();
        if (canConnect)
        {
            logger.LogInformation("Successfully connected to MySQL database");

            var tableExists = await context.TrainSchedules.AnyAsync();
            logger.LogInformation("Database tables already exist");
        }
        else
        {
            logger.LogWarning("Cannot connect to database");
            return;
        }

        if (!await context.TrainSchedules.AnyAsync())
        {
            logger.LogInformation("Seeding initial data...");
            await SeedDataAsync(context);
            logger.LogInformation("Database seeded successfully");
        }
        else
        {
            logger.LogInformation("Database already contains data, skipping seed");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while initializing the database.");
    }
}

async Task SeedDataAsync(TrainReservationDbContext context)
{
    var schedules = new List<TrainSchedule>
    {
        new TrainSchedule
        {
            TrainName = "London Express",
            Origin = "London",
            Destination = "Manchester",
            DepartureTime = new TimeSpan(8, 30, 0),
            ArrivalTime = new TimeSpan(11, 45, 0),
            OperatingDays = new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday },
            TotalSeats = 200,
            BasePrice = 45.50m,
            IsUnderMaintenance = false,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        },
        new TrainSchedule
        {
            TrainName = "Weekend Traveller",
            Origin = "Birmingham",
            Destination = "Edinburgh",
            DepartureTime = new TimeSpan(9, 0, 0),
            ArrivalTime = new TimeSpan(14, 30, 0),
            OperatingDays = new List<DayOfWeek> { DayOfWeek.Saturday, DayOfWeek.Sunday },
            TotalSeats = 150,
            BasePrice = 65.00m,
            IsUnderMaintenance = false,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        },
        new TrainSchedule
        {
            TrainName = "Coastal Line",
            Origin = "Brighton",
            Destination = "Portsmouth",
            DepartureTime = new TimeSpan(10, 15, 0),
            ArrivalTime = new TimeSpan(11, 45, 0),
            OperatingDays = new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday, DayOfWeek.Sunday },
            TotalSeats = 80,
            BasePrice = 18.75m,
            IsUnderMaintenance = false,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        }
    };

    await context.TrainSchedules.AddRangeAsync(schedules);
    await context.SaveChangesAsync();

    var today = DateTime.Today;
    var bookings = new List<Booking>
    {
        new Booking
        {
            PassengerName = "John Smith",
            TrainScheduleId = 1,
            TravelDate = today.AddDays(5),
            SeatsBooked = 2,
            PricePaid = 91.00m,
            IsRecurring = false,
            Recurrence = BookingRecurrence.None,
            Status = BookingStatus.Confirmed,
            CreatedAt = DateTime.Now.AddDays(-2),
            UpdatedAt = DateTime.Now.AddDays(-2)
        },
        new Booking
        {
            PassengerName = "Emma Watson",
            TrainScheduleId = 1,
            TravelDate = today.AddDays(-14),
            SeatsBooked = 1,
            PricePaid = 45.50m,
            IsRecurring = true,
            Recurrence = BookingRecurrence.Weekly,
            RecurrenceEndDate = today.AddDays(14),
            SpecialRequestNotes = "Weekly commute to Manchester",
            Status = BookingStatus.Confirmed,
            CreatedAt = DateTime.Now.AddDays(-20),
            UpdatedAt = DateTime.Now.AddDays(-20)
        },
        new Booking
        {
            PassengerName = "Michael Brown",
            TrainScheduleId = 2,
            TravelDate = today.AddDays(-3),
            SeatsBooked = 4,
            PricePaid = 260.00m,
            IsRecurring = false,
            Recurrence = BookingRecurrence.None,
            Status = BookingStatus.Completed,
            CreatedAt = DateTime.Now.AddDays(-10),
            UpdatedAt = DateTime.Now.AddDays(-10)
        },
        new Booking
        {
            PassengerName = "Sarah Johnson",
            TrainScheduleId = 3,
            TravelDate = today.AddDays(3),
            SeatsBooked = 1,
            PricePaid = 18.75m,
            IsRecurring = false,
            Recurrence = BookingRecurrence.None,
            Status = BookingStatus.Confirmed,
            CreatedAt = DateTime.Now.AddDays(-1),
            UpdatedAt = DateTime.Now.AddDays(-1)
        },
        new Booking
        {
            PassengerName = "David Wilson",
            TrainScheduleId = 1,
            TravelDate = today.AddDays(1),
            SeatsBooked = 3,
            PricePaid = 136.50m,
            IsRecurring = false,
            Recurrence = BookingRecurrence.None,
            Status = BookingStatus.Confirmed,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        }
    };

    await context.Bookings.AddRangeAsync(bookings);
    await context.SaveChangesAsync();

    var specialRequests = new List<SpecialRequest>
    {
        new SpecialRequest
        {
            BookingId = 1,
            Type = SpecialRequestType.WindowSeat,
            Details = "Two window seats together if possible",
            Status = SpecialRequestStatus.Pending,
            CreatedAt = DateTime.Now.AddDays(-2),
            UpdatedAt = DateTime.Now.AddDays(-2)
        },
        new SpecialRequest
        {
            BookingId = 3,
            Type = SpecialRequestType.ExtraLuggage,
            Details = "Family bringing 6 large suitcases",
            Status = SpecialRequestStatus.Fulfilled,
            CreatedAt = DateTime.Now.AddDays(-9),
            UpdatedAt = DateTime.Now.AddDays(-9)
        }
    };

    await context.SpecialRequests.AddRangeAsync(specialRequests);
    await context.SaveChangesAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
