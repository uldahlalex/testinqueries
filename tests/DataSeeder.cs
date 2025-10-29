using Bogus;
using sievefilteringinternational;

namespace xdeps;

public class DataSeeder(MyDbContext ctx)
{
    public async Task SeedData()
    {
        ctx.Database.EnsureCreated();


        for (int i = 0; i < 10_000; i++)
        {
            new Faker<Post>()
                .RuleFor(p => p.Title, f => f.Lorem.Sentence(5, 10))
                .RuleFor(p => p.LikeCount, f => f.Random.Int(0, 1_000_000))
                .RuleFor(p => p.CommentCount, f => f.Random.Int(0, 500_000))
                .RuleFor(p => p.DateCreated, f => f.Date.Past(2).ToUniversalTime())
                .GenerateLazy(1)
                .ToList()
                .ForEach(p => ctx.Posts.Add(p));
            
            ctx.SaveChanges();
            ctx.ChangeTracker.Clear();
        }
    }
}