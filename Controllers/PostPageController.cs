using EPiServer.Web.Mvc;
using Microsoft.AspNetCore.Mvc;
using optimizely_demo.Models.Pages;
using optimizely_demo.Models.ViewModels;

namespace optimizely_demo.Controllers;

public class PostPageController : PageController<PostPage>
{
    public IActionResult Index(PostPage currentPage)
    {
        var model = new PostPageViewModel
        {
            Title = currentPage.Title,
            PostCategory = currentPage.PostCategory,
            PublishedDate = currentPage.PublishedDate,
            Author = currentPage.Author,
            Summary = currentPage.Summary,
            BodyContent = currentPage.BodyContent,
            CoverImage = currentPage.CoverImage?.ToString()
        };

        return View(model);
    }
}