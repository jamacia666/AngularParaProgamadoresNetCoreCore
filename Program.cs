using NetKubernetes.Middleware;
using Microsoft.EntityFrameworkCore;
using NetKubernetes.Data;
using NetKubernetes.Data.Inmuebles;
using Microsoft.AspNetCore.Mvc.Authorization;
using AutoMapper;
using NetKubernetes.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using NetKubernetes.Token;
using NetKubernetes.Data.Usuarios;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authorization;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Threading.Tasks;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // DB
        builder.Services.AddDbContext<AppDbContext>(opt =>
        {
            opt.LogTo(
                Console.WriteLine,
                new[] { DbLoggerCategory.Database.Command.Name },
                LogLevel.Information
            ).EnableSensitiveDataLogging();

            opt.UseSqlServer(builder.Configuration.GetConnectionString("SQLServerConnection")!);
        });

        // Repositorios
        builder.Services.AddScoped<IInmuebleRepository, InmuebleRepository>();
        builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

        // AutoMapper (versión 12)
        builder.Services.AddAutoMapper(typeof(Program));

        // Controllers + autorización global
        builder.Services.AddControllers(opt =>
        {
            var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
            opt.Filters.Add(new AuthorizeFilter(policy));
        });

        // Swagger
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // Identity
        var builderSecurity = builder.Services.AddIdentityCore<Usuario>();
        var identityBuilder = new IdentityBuilder(builderSecurity.UserType, builder.Services);
        identityBuilder.AddEntityFrameworkStores<AppDbContext>();
        identityBuilder.AddSignInManager<SignInManager<Usuario>>();

        builder.Services.AddSingleton<ISystemClock, SystemClock>();

        // JWT: REGISTRO CORRECTO
        builder.Services.AddScoped<IJwtGenerador, JwtGenerador>();
        builder.Services.AddScoped<IUsuarioSesion, UsuarioSesion>();

       // var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("Mi palabra secreta"));
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])
);


        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = key
                };
            });




            

        // CORS
        builder.Services.AddCors(opt => opt.AddPolicy("corsapp", builder =>
        {
            builder.WithOrigins("*").AllowAnyMethod().AllowAnyHeader();
        }));

        // Build
        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseMiddleware<ManagerMiddleware>();

        app.UseAuthentication();
        app.UseCors("corsapp");

        app.UseAuthorization();

        app.MapControllers();

        using(var ambiente = app.Services.CreateScope())
        {
            var services = ambiente.ServiceProvider;
            try
            {
                var userManager = services.GetRequiredService<UserManager<Usuario>>();
                 var contexto = services.GetRequiredService<AppDbContext>();
                   await contexto.Database.MigrateAsync();
                   await LoadDatabase.InsertarData(contexto,userManager);
                           }
            catch (Exception ex)
            {
                var logger = services.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "Ocurrió un error durante la migración .");
            }           
           
            

           
        }


        app.Run();
    }
}
