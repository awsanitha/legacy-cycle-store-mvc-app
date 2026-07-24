using Microsoft.AspNetCore.Mvc;

/// <summary>
/// URL helper extensions for web resources.
/// </summary>
public static class UrlExtensions
{
    /// <summary>
    /// Returns a URL-based path for embedded resources.
    /// Note: WebResource.axd is not available in ASP.NET Core.
    /// Use static files served from wwwroot instead.
    /// </summary>
    public static string WebResource(this IUrlHelper urlHelper, Type type, string resourcePath)
    {
        // WebResource.axd is not available in ASP.NET Core.
        // This stub preserves the method signature for compatibility.
        // Embedded resources should be served as static files from wwwroot.
        return $"/{resourcePath.Replace('.', '/').TrimStart('/')}";
    }
}
