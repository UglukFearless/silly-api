using Microsoft.AspNetCore.Mvc.ApiExplorer;

namespace SillyApi.Swagger;

/// <summary>
/// OpenAPI supports only a fixed set of HTTP methods.
/// This provider remaps custom verbs to POST for documentation generation,
/// while endpoint routing still uses the original verb.
/// </summary>
public sealed class UnsupportedHttpMethodApiDescriptionProvider : IApiDescriptionProvider
{
    private const string OriginalHttpMethodKey = "x-original-http-method";
    private const string OriginalRelativePathKey = "x-original-relative-path";

    private static readonly HashSet<string> SupportedMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "GET",
        "PUT",
        "POST",
        "DELETE",
        "OPTIONS",
        "HEAD",
        "PATCH",
        "TRACE",
    };

    public int Order => 1000;

    public void OnProvidersExecuting(ApiDescriptionProviderContext context)
    {
    }

    public void OnProvidersExecuted(ApiDescriptionProviderContext context)
    {
        foreach (var apiDescription in context.Results)
        {
            if (string.IsNullOrWhiteSpace(apiDescription.HttpMethod))
                continue;

            if (SupportedMethods.Contains(apiDescription.HttpMethod))
                continue;

            var originalHttpMethod = apiDescription.HttpMethod;
            var originalRelativePath = apiDescription.RelativePath ?? string.Empty;

            apiDescription.ActionDescriptor.Properties[OriginalHttpMethodKey] = originalHttpMethod;
            apiDescription.ActionDescriptor.Properties[OriginalRelativePathKey] = originalRelativePath;
            apiDescription.HttpMethod = "POST";

            if (HasPostConflict(context.Results, apiDescription, originalRelativePath))
            {
                apiDescription.RelativePath = BuildSyntheticRelativePath(originalRelativePath, originalHttpMethod);
            }
        }
    }

    private static bool HasPostConflict(IEnumerable<ApiDescription> apiDescriptions, ApiDescription current, string originalRelativePath)
    {
        return apiDescriptions.Any(other =>
            !ReferenceEquals(other, current)
            && string.Equals(other.RelativePath, originalRelativePath, StringComparison.OrdinalIgnoreCase)
            && string.Equals(other.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase));
    }

    private static string BuildSyntheticRelativePath(string originalRelativePath, string originalHttpMethod)
    {
        var suffix = $"__{originalHttpMethod.ToLowerInvariant()}";
        var trimmedPath = originalRelativePath.TrimEnd('/');

        if (string.IsNullOrWhiteSpace(trimmedPath))
            return suffix;

        return $"{trimmedPath}/{suffix}";
    }
}
