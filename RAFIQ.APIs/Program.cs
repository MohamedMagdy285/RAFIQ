
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using RAFIQ.APIs.Extentions;
using RAFIQ.APIs.Middlewares;
using RAFIQ.Application.auth;
using RAFIQ.Application.Configurations;
using RAFIQ.Infrastructure;
using RAFIQ.Infrastructure.Identity;
using RAFIQ.Infrastructure.Identity.Data.DataSeed;
using RAFIQ.Infrastructure.Persistence.Data;
using RAFIQ.Infrastructure.Persistence.Data.DataSeed;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Text.Json.Serialization;

namespace RAFIQ.APIs
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            #region configuration

            builder.Services.AddControllers()
                 .AddJsonOptions(options =>
                 {
                     options.JsonSerializerOptions.Converters.Add(
                         new JsonStringEnumConverter()
                     );
                 });
            
            builder.Services.AddSwaggerServices();

            builder.Services.AddDbContext<RafiqContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.Configure<ThumbnailOptions>(builder.Configuration.GetSection("ThumbnailOptions"));

            builder.Services.AddApplicationServices();
            
            builder.Services.AddStorageServices(builder.Configuration);
            
            builder.Services.AddIdentityServices(builder.Configuration);
            #endregion
            builder.Services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders =
                    ForwardedHeaders.XForwardedFor |
                    ForwardedHeaders.XForwardedProto;

                options.ForwardLimit = 1;
            });
            var app = builder.Build();
            #region Seeding Data
            using var scope = app.Services.CreateScope();

            var service = scope.ServiceProvider;

            var roleManager = service.GetRequiredService<RoleManager<IdentityRole>>();

            await RafiqIdentityContextSeeder.SeedRolesAsync(roleManager);

            var userManager = service.GetRequiredService<UserManager<AppUser>>();

            await RafiqIdentityContextSeeder.SeedUsersAsync(userManager);

            var context = service.GetRequiredService<RafiqContext>();

            await RafiqContextSeeder.SeedInfoAsync(context);
            #endregion

            #region Middlewares
            app.UseForwardedHeaders();

            app.UseMiddleware<ExceptionMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwaggerMiddlewares();
            }

            app.UseStaticFiles();

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
            #endregion
        }
    }
}
