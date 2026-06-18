using Laboratorio12NET.Infrastructure;
using Laboratorio12NET.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Connection string
var connectionString = "Server=YUDITH\\SQLEXPRESS;Database=Laboratorio12NET;Trusted_Connection=True;TrustServerCertificate=True;";

// Configurar DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Registrar servicios
builder.Services.AddScoped<EstudianteService>();
builder.Services.AddScoped<InstructorService>();
builder.Services.AddScoped<CursoService>();
builder.Services.AddScoped<MatriculaService>();
builder.Services.AddScoped<PagoService>();

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();