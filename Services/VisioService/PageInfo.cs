namespace eSplitDimension.Services.VisioService;

public class PageInfo
{
    public required string PageId { get; set; }
    
    public required string PageName { get; set; }

    public required bool Background { get; set; }

    public required string BackPage { get; set; }

    public required HashSet<Uri> UsedMedia { get; set; }
}