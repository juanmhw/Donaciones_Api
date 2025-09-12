using Donaciones_Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Controllers + JSON (ignorar ciclos y camelCase)
builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

// CORS (abre todo; ajusta en prod si quieres)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// DbContext: toma la conn string de ConnectionStrings__DefaultConnection (env var en Docker)
builder.Services.AddDbContext<DonacionesBeniContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<DonacionesBeniContext>(opt =>
    opt.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sql => sql.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorNumbersToAdd: null
        )));


var app = builder.Build();

// Swagger solo en desarrollo (en prod normalmente se quita)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ⛔ En contenedor NO uses HTTPS redirection si no tienes endpoint/cert configurado
// app.UseHttpsRedirection();

app.UseRouting();
app.UseCors("AllowAll");
app.UseAuthorization();

app.MapControllers();

// Endpoint simple para healthchecks
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// ✅ Aplica migraciones ANTES de Run()
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DonacionesBeniContext>();
    db.Database.Migrate();
}

app.Run();


//Server=DESKTOP-185FK7B\\TOTOMHW;Database=DonacionesBeni;Trusted_Connection=True;TrustServerCertificate=True;
//"workstation id=DonacionesBeni.mssql.somee.com;packet size=4096;user id=juanmhw_SQLLogin_1;pwd=gkm37gzhdb;data source=DonacionesBeni.mssql.somee.com;persist security info=False;initial catalog=DonacionesBeni;TrustServerCertificate=True"