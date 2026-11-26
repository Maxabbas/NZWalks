using Microsoft.EntityFrameworkCore;
using NZWalks.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); // ضروري
builder.Services.AddSwaggerGen();           // مولد Swagger

builder.Services.AddDbContext<NZWalksDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("NZWalks"));
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();    // يولّد /swagger/v1/swagger.json
    app.UseSwaggerUI();  // يفتح واجهة /swagger  ← هذا السطر كان ناقصًا عندك
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();