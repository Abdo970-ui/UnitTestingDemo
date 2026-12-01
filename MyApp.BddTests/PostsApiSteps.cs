using System.Net.Http.Json;
using Reqnroll;

namespace MyApp.BddTests;

[Binding]
public class PostsApiSteps
{
    private readonly ApiContext _context;

    public PostsApiSteps(ApiContext context)
    {
        _context = context;
    }

    [When("I request the post with id {int}")]
    public async Task WhenIRequestThePostWithId(int id)
    {
        _context.Response = await _context.Client.GetAsync($"/posts/{id}");
    }

    [Then("the response status should be {int}")]
    public void ThenTheResponseStatusShouldBe(int expected)
    {
        Assert.Equal(expected, (int)_context.Response!.StatusCode);
    }

    [Then("the post title should be {string}")]
    public async Task ThenThePostTitleShouldBe(string expected)
    {
        var post = await _context.Response!.Content.ReadFromJsonAsync<PostDto>();

        Assert.NotNull(post);
        Assert.Equal(expected, post.Title);
    }
    [When("I create a post with title {string}")]
    public async Task WhenICreateAPostWithTitle(string title)
    {
        var newPost = new { UserId = 1, Title = title, Body = "Some body" };

        _context.Response = await _context.Client.PostAsJsonAsync("/posts", newPost);
    }
}

public record PostDto(int Id, int UserId, string Title, string Body);