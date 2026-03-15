using Microsoft.OpenApi;
using SillyApi.Attributes;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace SillyApi.Swagger;

public class SillyOperationFilter : IOperationFilter
{
    private const string OriginalHttpMethodKey = "x-original-http-method";
    private const string OriginalRelativePathKey = "x-original-relative-path";

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var hasFuckAttribute = context.MethodInfo.GetCustomAttributes(typeof(HttpFuckAttribute), true).Any();

        if (!hasFuckAttribute)
            return;

        var originalHttpMethod = "FUCK";
        if (context.ApiDescription.ActionDescriptor.Properties.TryGetValue(OriginalHttpMethodKey, out var methodObj)
            && methodObj is string methodName
            && !string.IsNullOrWhiteSpace(methodName))
        {
            originalHttpMethod = methodName;
        }

        var originalRelativePath = context.ApiDescription.RelativePath ?? string.Empty;
        if (context.ApiDescription.ActionDescriptor.Properties.TryGetValue(OriginalRelativePathKey, out var pathObj)
            && pathObj is string pathValue
            && !string.IsNullOrWhiteSpace(pathValue))
        {
            originalRelativePath = pathValue;
        }

        operation.OperationId = $"{context.MethodInfo.Name}_{originalHttpMethod}";
        operation.Description = $"OpenAPI does not support custom HTTP verbs, so this operation is documented as POST. Runtime verb is {originalHttpMethod}. Runtime path is /{originalRelativePath}.";
    }
}
