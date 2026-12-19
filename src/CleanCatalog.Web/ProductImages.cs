namespace CleanCatalog.Web;

/// <summary>Finds the pictures of the products in wwwroot/images.</summary>
public sealed class ProductImages(IWebHostEnvironment environment)
{
    private const string Missing = "noimage.svg";

    public string UrlOf(string? image)
    {
        // Only the name, so nobody can point to a file of another folder.
        var name = Path.GetFileName(image);
        var exists = !string.IsNullOrEmpty(name)
            && environment.WebRootFileProvider.GetFileInfo($"images/{name}").Exists;
        return $"~/images/{(exists ? name : Missing)}";
    }
}
