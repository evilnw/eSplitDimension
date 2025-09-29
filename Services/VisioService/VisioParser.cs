using System.Xml.Linq;
using System.Xml;
using System.Text;
using System.Text.RegularExpressions;
using System.IO.Packaging;

namespace eSplitDimension.Services.VisioService;

class VisioParser
{
    public static async Task<byte[]> ReadAllBytesFromStreamAsync(
        Stream stream,
        CancellationToken cancellationToken = default)
    {
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms, cancellationToken);
        return ms.ToArray();
    }

    public static async Task<XDocument> GetXMLFromPartAsync(
        PackagePart packagePart,
        CancellationToken cancellationToken = default)
    {
        using var partStream = packagePart.GetStream();
        var partXml = await XDocument.LoadAsync(partStream, LoadOptions.None, cancellationToken);
        return partXml;
    }

    public static bool IsTextValue(string input)
        => input != null && Regex.IsMatch(input, @"\p{L}");

    public static async Task FlushStreamAsync(
        XDocument doc,
        Stream stream,
        CancellationToken cancellationToken = default)
    {
        stream.SetLength(0);
        var settings = new XmlWriterSettings
        {
            Encoding = new UTF8Encoding(false),
            Indent = true,
            Async = true
        };

        using var writer = XmlWriter.Create(stream, settings);
        await doc.SaveAsync(writer, cancellationToken);
        await writer.FlushAsync();
    }
}
