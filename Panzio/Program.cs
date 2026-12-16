using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Panzio.Data;
using Panzio.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddSwaggerGen(options =>
{
    options.UseInlineDefinitionsForEnums();
});

builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<GuestService>();
builder.Services.AddScoped<ReviewService>();
builder.Services.AddScoped<ReportsService>();
builder.Services.AddScoped<RoomService>();
builder.Services.AddScoped<RoomTypeService>();

builder.Services.AddControllers();

builder.Services.AddDbContext<HotelDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Hotel API v1");
    });
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
