using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using System.ComponentModel.DataAnnotations;

namespace optimizely_demo.Models.Pages;

[ContentType(
    DisplayName = "Post Page",
    GUID = "b2c3d4e5-f6a7-8901-bcde-f12345678901",
    Description = "A blog post page")]
public class PostPage : PageData
{
    [Display(Name = "Title", Order = 10, GroupName = SystemTabNames.Content)]
    public virtual string Title { get; set; }

    [Display(Name = "Category", Order = 20, GroupName = SystemTabNames.Content)]
    public virtual string PostCategory { get; set; }

    [Display(Name = "Published Date", Order = 30, GroupName = SystemTabNames.Content)]
    public virtual DateTime PublishedDate { get; set; }

    [Display(Name = "Author", Order = 40, GroupName = SystemTabNames.Content)]
    public virtual string Author { get; set; }

    [Display(Name = "Summary", Order = 50, GroupName = SystemTabNames.Content)]
    public virtual string Summary { get; set; }

    [Display(Name = "Body Content", Order = 60, GroupName = SystemTabNames.Content)]
    public virtual XhtmlString BodyContent { get; set; }

    [Display(Name = "Cover Image", Order = 70, GroupName = SystemTabNames.Content)]
    public virtual Url CoverImage { get; set; }
}