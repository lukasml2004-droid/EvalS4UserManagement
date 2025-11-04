using Microsoft.EntityFrameworkCore;
using UserManagement.Business.Services;
using UserManagement.Core.Interfaces.Repositories;
using UserManagement.Core.Interfaces.Services;
using UserManagement.Core.Mappings;
using UserManagement.Data.Context;
using UserManagement.Data.Repositories;
using UserManagement.Data.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

// Configuration de la base de données
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("UserManagement.API")));

// Injection des dépendances - Repositories
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddAutoMapper(typeof(UserMappingProfile));
builder.Services.AddAutoMapper(typeof(RoleMappingProfile));
builder.Services.AddAutoMapper(typeof(CommentMappingProfile));


// OU si tu as plusieurs profils dans l'assembly
builder.Services.AddAutoMapper(typeof(UserMappingProfile).Assembly);
builder.Services.AddAutoMapper(typeof(RoleMappingProfile).Assembly);
builder.Services.AddAutoMapper(typeof(CommentMappingProfile).Assembly);



// OU version plus explicite
builder.Services.AddAutoMapper(cfg => {
    cfg.AddProfile<UserMappingProfile>();
    cfg.AddProfile<RoleMappingProfile>();
});
// Injection des dépendances - Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IRoleService, CommentService>();

// Configuration AutoMapper
builder.Services.AddAutoMapper(typeof(Program).Assembly);

// Configuration des Controllers
builder.Services.AddControllers();

// Configuration Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "UserManagement API",
        Version = "v1",
        Description = "API pour la gestion des utilisateurs"
    });
});

// CORS (permettre toutes les origines en développement)
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevelopmentPolicy",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

// Health Checks simple (sans dépendance EntityFrameworkCore)
builder.Services.AddHealthChecks();

var app = builder.Build();

// Configuration du pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "UserManagement API v1");
        c.RoutePrefix = string.Empty; // Swagger à la racine
    });
    app.UseCors("DevelopmentPolicy");
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Health check simple
app.MapHealthChecks("/health");

app.Run();