using System.IO.Packaging;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;

namespace eSplitDimension.Services.VisioService;

public class PagesExtractorService
{

    public async Task<IEnumerable<PageData>> ExtractPagesAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        var documentInfo = await GetPageInfosAsync(stream, cancellationToken);
        var pageFiles = new List<PageData>();

        foreach (var pageInfo in documentInfo.PageInfos.Where(p => !p.Background))
        {
            using var pageStream = new MemoryStream();
            stream.Position = 0;
            await stream.CopyToAsync(pageStream, cancellationToken);

            var pagesToKeep = GetRelatedPages(pageInfo.PageId, documentInfo.PageInfos);
            await RemovePagesExceptAsync(pageStream, pagesToKeep, documentInfo, cancellationToken);

            pageFiles.Add(new PageData()
            {
                PageName = pageInfo.PageName,
                Content = pageStream.ToArray()
            });
        }

        return pageFiles;
    }


    private async Task<DocumentInfo> GetPageInfosAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        var result = new DocumentInfo
        {
            UsedMedia = new HashSet<Uri>(),
            PageInfos = new List<PageInfo>()
        };

        using var package = Package.Open(stream);

        var documentRel = package.GetRelationshipsByType("http://schemas.microsoft.com/visio/2010/relationships/document").First();
        Uri docUri = PackUriHelper.ResolvePartUri(new Uri("/", UriKind.Relative), documentRel.TargetUri);
        var documentPart = package.GetPart(docUri);

        var pagesRel = documentPart.GetRelationshipsByType("http://schemas.microsoft.com/visio/2010/relationships/pages").First();
        Uri pagesUri = PackUriHelper.ResolvePartUri(documentPart.Uri, pagesRel.TargetUri);
        var pagesPart = package.GetPart(pagesUri);
        var xmlPages = await VisioParser.GetXMLFromPartAsync(pagesPart, cancellationToken);

        var pageRels = pagesPart.GetRelationshipsByType("http://schemas.microsoft.com/visio/2010/relationships/page").ToList();
        foreach (var pageRel in pageRels)
        {
            var xmlPage = xmlPages.XPathSelectElement($"/v:Pages/v:Page[v:Rel/@r:id='{pageRel.Id}']", VisioNamespaces.Manager);
            var pageInfo = new PageInfo
            {
                PageId = xmlPage.Attribute("ID").Value,
                PageName = xmlPage.Attribute("Name").Value,
                Background = xmlPage.Attribute("Background")?.Value == "1",
                BackPage = xmlPage.Attribute("BackPage")?.Value,
                UsedMedia = new HashSet<Uri>()
            };

            Uri pageUri = PackUriHelper.ResolvePartUri(pagesPart.Uri, pageRel.TargetUri);
            var pagePart = package.GetPart(pageUri);

            var imageRels = pagePart.GetRelationshipsByType("http://schemas.openxmlformats.org/officeDocument/2006/relationships/image").ToList();
            foreach (var imageRel in imageRels)
            {
                var mediaUri = PackUriHelper.ResolvePartUri(pagePart.Uri, imageRel.TargetUri);
                pageInfo.UsedMedia.Add(mediaUri);
            }

            var oleObjectRels = pagePart.GetRelationshipsByType("http://schemas.openxmlformats.org/officeDocument/2006/relationships/oleObject").ToList();
            foreach (var oleObjectRel in oleObjectRels)
            {
                var mediaUri = PackUriHelper.ResolvePartUri(pagePart.Uri, oleObjectRel.TargetUri);
                pageInfo.UsedMedia.Add(mediaUri);
            }

            result.PageInfos.Add(pageInfo);
        }

        result.UsedMedia = await GetMastersUsedMediaAsync(package, documentPart, cancellationToken);

        return result;

    }


    private HashSet<string> GetRelatedPages(string pageId, List<PageInfo> pageInfos)
    {
        var infoLookup = pageInfos.ToDictionary(i => i.PageId);

        return Enumerable.Range(0, pageInfos.Count)
            .Aggregate(new HashSet<string>(), (visited, _) =>
            {
                if (!visited.Any())
                {
                    visited.Add(pageId);
                }
                else
                {
                    var last = visited.Last();
                    if (infoLookup.TryGetValue(last, out var info) && !string.IsNullOrEmpty(info.BackPage))
                    {
                        visited.Add(info.BackPage);
                    }
                }
                return visited;
            });
    }

    private async Task<HashSet<Uri>> GetMastersUsedMediaAsync(
        Package package,
        PackagePart documentPart,
        CancellationToken cancellationToken = default)
    {
        var mastersRel = documentPart
            .GetRelationshipsByType("http://schemas.microsoft.com/visio/2010/relationships/masters")
            .FirstOrDefault();

        if (mastersRel == null)
            return new HashSet<Uri>();

        var usedMedia = new HashSet<Uri>();
        Uri mastersUri = PackUriHelper.ResolvePartUri(documentPart.Uri, mastersRel.TargetUri);
        var mastersPart = package.GetPart(mastersUri);
        var xmlMasters = await VisioParser.GetXMLFromPartAsync(mastersPart, cancellationToken);

        var masterRels = mastersPart.GetRelationshipsByType("http://schemas.microsoft.com/visio/2010/relationships/master").ToList();
        foreach (var masterRel in masterRels)
        {
            var xmlMaster = xmlMasters.XPathSelectElement(
                $"/v:Masters/v:Master[v:Rel/@r:id='{masterRel.Id}']",
                VisioNamespaces.Manager);

            Uri masterUri = PackUriHelper.ResolvePartUri(mastersPart.Uri, masterRel.TargetUri);
            var masterPart = package.GetPart(masterUri);

            var imageRels = masterPart.GetRelationshipsByType("http://schemas.openxmlformats.org/officeDocument/2006/relationships/image").ToList();
            foreach (var imageRel in imageRels)
            {
                var mediaUri = PackUriHelper.ResolvePartUri(masterPart.Uri, imageRel.TargetUri);
                usedMedia.Add(mediaUri);
            }
        }

        return usedMedia;
    }

    private async Task RemovePagesExceptAsync(
        Stream stream,
        HashSet<string> pagesToKeep,
        DocumentInfo info,
        CancellationToken cancellationToken = default)
    {
        using var package = Package.Open(stream, FileMode.Open, FileAccess.ReadWrite);
        var documentRel = package.GetRelationshipsByType("http://schemas.microsoft.com/visio/2010/relationships/document").First();
        Uri docUri = PackUriHelper.ResolvePartUri(new Uri("/", UriKind.Relative), documentRel.TargetUri);
        var documentPart = package.GetPart(docUri);

        var pagesRel = documentPart.GetRelationshipsByType("http://schemas.microsoft.com/visio/2010/relationships/pages").First();
        Uri pagesUri = PackUriHelper.ResolvePartUri(documentPart.Uri, pagesRel.TargetUri);
        var pagesPart = package.GetPart(pagesUri);
        
        var pagesStream = pagesPart.GetStream(FileMode.Open, FileAccess.ReadWrite);
        var xmlPages = await XDocument.LoadAsync(pagesStream, LoadOptions.None, cancellationToken);

        var pageRels = pagesPart.GetRelationshipsByType("http://schemas.microsoft.com/visio/2010/relationships/page").ToList();

        var mediaToRemoveUrls = new HashSet<Uri>();
        for (var i = pageRels.Count - 1; i >= 0; --i)
        {
            var pageRel = pageRels.ElementAt(i);
            Uri pageUri = PackUriHelper.ResolvePartUri(pagesPart.Uri, pageRel.TargetUri);

            var xmlPage = xmlPages.XPathSelectElement($"/v:Pages/v:Page[v:Rel/@r:id='{pageRel.Id}']", VisioNamespaces.Manager);
            var pageId = xmlPage.Attribute("ID").Value;
            if (!pagesToKeep.Contains(pageId))
            {
                xmlPage.Remove();
                package.DeletePart(pageUri);
                pagesPart.DeleteRelationship(pageRel.Id);
                var pageInfo = info.PageInfos.Find(x => x.PageId == pageId);
                mediaToRemoveUrls.UnionWith(pageInfo.UsedMedia);
            }
        }

        var mediaToKeepUrls = new HashSet<Uri>();
        mediaToKeepUrls.UnionWith(info.UsedMedia);
        foreach (var pageIdToKeep in pagesToKeep)
        {
            var pageInfo = info.PageInfos.Find(x => x.PageId == pageIdToKeep);
            mediaToKeepUrls.UnionWith(pageInfo.UsedMedia);
        }

        foreach (var mediaToRemoveUrl in mediaToRemoveUrls)
        {
            if (!mediaToKeepUrls.Contains(mediaToRemoveUrl))
                package.DeletePart(mediaToRemoveUrl);
        }

        pagesStream.SetLength(0);

        using var writer = XmlTextWriter.Create(
            pagesStream,
            new XmlWriterSettings() { Encoding = new UTF8Encoding(false), Async = true });
        await xmlPages.SaveAsync(writer, cancellationToken);

        package.Flush();
    }
}