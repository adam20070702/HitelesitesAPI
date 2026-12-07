using HitelesitesAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HitelesitesIdentity
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<HitelesitContext>(options =>
                options.UseMySQL(builder.Configuration.GetConnectionString("HitelesitIdentityConnection")));

            builder.Services.AddIdentityServer(options =>
            {
                options.IssuerUri = "http://localhost:5000";
            })
            .AddInMemoryApiScopes(Config.ApiScopes)
            .AddInMemoryApiResources(Config.ApiResources)
            .AddInMemoryClients(Config.Clients)
            .AddResourceOwnerValidator<HitelesitesPasswordValidator>()
            .AddProfileService<HitelesitesProfileService>()
            .AddDeveloperSigningCredential();

            var app = builder.Build();

            app.UseIdentityServer();
            app.MapGet("/", () => "Hello World!");

            app.Run();
        }
    }
}