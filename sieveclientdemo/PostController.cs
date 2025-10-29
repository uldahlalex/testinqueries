using Microsoft.AspNetCore.Mvc;
using Sieve.Models;

namespace sievefilteringinternational;

public class PostController(IPostService postService) : ControllerBase
{
    [HttpPost(nameof(GetPosts))]
    public async Task<List<Post>> GetPosts([FromBody]SieveModel sieveModel)
    {
        return await postService.GetPosts(sieveModel);
    }
}