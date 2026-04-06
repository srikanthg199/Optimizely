namespace optimizely_demo.Models.ViewModels;

public class PostPageViewModel
{
    public string Title { get; set; }
    public string PostCategory { get; set; }
    public DateTime PublishedDate { get; set; }
    public string Author { get; set; }
    public string Summary { get; set; }
    public EPiServer.Core.XhtmlString BodyContent { get; set; }
    public string CoverImage { get; set; }
}