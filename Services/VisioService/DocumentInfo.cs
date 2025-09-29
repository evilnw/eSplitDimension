namespace eSplitDimension.Services.VisioService;

public class DocumentInfo
{
    public required HashSet<Uri> UsedMedia { get; set; }
    
    public required List<PageInfo> PageInfos { get; set; }
}