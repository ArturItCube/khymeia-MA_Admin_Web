using Khymeia.Api;
using Khymeia.Api.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<KhymeiaDbContext>(options =>
    options.UseSqlServer(connectionString));

// Controllers + JSON (preserve refs for scaffolded nav props)
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Authorization (policies si abiliteranno quando colleghi Entra ID)
builder.Services.AddAuthorization();

// DI: repositories & services
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IDoctorPatientLinkRepository, DoctorPatientLinkRepository>();
builder.Services.AddScoped<IAuditLogger, AuditLogger>();
builder.Services.AddScoped<IOutboxWriter, OutboxWriter>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Khymeia API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

// Per Entra ID
// app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();
app.Run();
