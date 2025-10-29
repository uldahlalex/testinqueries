using Microsoft.EntityFrameworkCore;
using Sieve.Services;
using sievefilteringinternational;
using Testcontainers.PostgreSql;

public class Program
{
    public static void ConfigureServices(IServiceCollection services)
    {
        services.AddScoped<ISieveProcessor, SieveProcessor>();
        services.AddControllers();
        services.AddOpenApiDocument();
        services.AddScoped<IPostService, PostService>();
        services.AddCors();

        var postgresContainer = new PostgreSqlBuilder().Build();
        postgresContainer.StartAsync().GetAwaiter().GetResult();

        services.AddDbContext<MyDbContext>((provider, optionsBuilder) =>
        {
            optionsBuilder.UseNpgsql(postgresContainer.GetConnectionString());
        });

    }
    
    public static void Main()
    {
        var builder = WebApplication.CreateBuilder();

        ConfigureServices(builder.Services);
        
        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var ctx = scope.ServiceProvider.GetRequiredService<MyDbContext>();
            ctx.Database.EnsureCreated();
            ctx.Posts.Add(new Post()
            {
                CommentCount = 12344512,
                LikeCount = 21321387,
                Title = "kim kardahisna post with ton of engangement",
                DateCreated = DateTime.UtcNow,
                Id = 1
            });
            ctx.Posts.Add(new Post()
            {
                CommentCount = 2,
                LikeCount = 1,
                Title = "bobs post of his food which noone cares about",
                DateCreated = DateTime.UtcNow,
                Id = 2
            });
            ctx.SaveChanges();
        }

        app.UseCors(config => config.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin().SetIsOriginAllowed(_ => true));
        app.MapControllers();
        app.UseOpenApi();
        app.UseSwaggerUi();
        app.GenerateApiClientsFromOpenApi("/client/src/generated-ts-client.ts").GetAwaiter().GetResult();

        app.Run();

    }
}

