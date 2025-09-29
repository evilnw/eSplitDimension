namespace eSplitDimension.Utilities;

public class FileNameHelper
{
    public static string GetSafeFileName(string filename)
    {
        char[] invalidChars = Path.GetInvalidFileNameChars();
        foreach (char c in invalidChars)
        {
            filename = filename.Replace(c.ToString(), "_");
        }
        return filename;
    }
}