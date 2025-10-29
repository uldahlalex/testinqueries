using System.Text.Json;
using Sieve.Models;
using sievefilteringinternational;
using SieveQueryBuilder;

namespace xdeps;

public class MyQueryTests(MyDbContext myDbContext, 
    IPostService postService,
    ITestOutputHelper outputHelper,
    DataSeeder seeder)
{

    [Fact]
    public async Task WhenSeedingALotOfData_FilteringCanFindPostsWithOver10Likes()
    {
        await seeder.SeedData();
        
        var query = SieveQueryBuilder<Post>.Create()
            .FilterGreaterThan(p => p.LikeCount, 10);

        var model = query.BuildSieveModel();
        outputHelper.WriteLine(JsonSerializer.Serialize(model));

        var actual = await postService.GetPosts(model);
        outputHelper.WriteLine(JsonSerializer.Serialize(actual));
        
        Assert.All(actual, post =>
        {
            Assert.True(post.LikeCount > 10);
        });

    }
    
    [Fact]
    public async Task FullTextSearchWithFilter_CanFindExactEntry()
    {
        await seeder.SeedData();

        var randomPost = myDbContext.Posts
            .OrderBy(p => Guid.NewGuid())
            .First();

        var query = SieveQueryBuilder<Post>.Create()
            .FilterEquals(p => p.Title, randomPost.Title);
        

        var model = query.BuildSieveModel();
        outputHelper.WriteLine(JsonSerializer.Serialize(model));

        var actual = await postService.GetPosts(model);
        outputHelper.WriteLine(JsonSerializer.Serialize(actual));
        
        Assert.All(actual, post =>
        {
            Assert.Equal(post.Title, randomPost.Title);
        });

    }
}