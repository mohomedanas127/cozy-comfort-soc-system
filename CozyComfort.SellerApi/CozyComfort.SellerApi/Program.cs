using Microsoft.EntityFrameworkCore;
using CozyComfort.SellerApi.Data;
using CozyComfort.SellerApi.Services;

var builder = WebApplication.CreateBuilder(args);

var conn = builder.Configuration.GetConnectionString("conn");
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(conn));


builder.Services.AddHttpClient<DistributorClient>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7194/"); 
});


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
