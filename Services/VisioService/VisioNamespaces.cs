using System.Xml;

namespace eSplitDimension.Services.VisioService;

public static class VisioNamespaces
{
    private static readonly NameTable SharedNameTable = new();

    public static readonly XmlNamespaceManager Manager = CreateNamespaceManager();

    private static XmlNamespaceManager CreateNamespaceManager()
    {
        var namespaceManager = new XmlNamespaceManager(SharedNameTable);

        namespaceManager.AddNamespace("v",  "http://schemas.microsoft.com/office/visio/2012/main");
        namespaceManager.AddNamespace("r",  "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
        namespaceManager.AddNamespace("dc", "http://purl.org/dc/elements/1.1/");
        namespaceManager.AddNamespace("cp", "http://schemas.openxmlformats.org/package/2006/metadata/core-properties");
        namespaceManager.AddNamespace("ep", "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties");

        return namespaceManager;
    }
}