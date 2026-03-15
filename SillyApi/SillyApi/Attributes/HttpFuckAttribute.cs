using Microsoft.AspNetCore.Mvc.Routing;

namespace SillyApi.Attributes;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public class HttpFuckAttribute : HttpMethodAttribute
{
    private static readonly IEnumerable<string> _supportedMethods = new[] { "FUCK" };

    public HttpFuckAttribute() : base(_supportedMethods) {}

    public HttpFuckAttribute(string template) : base(_supportedMethods, template)
    {
        if (string.IsNullOrWhiteSpace(template))
            throw new ArgumentNullException(nameof(template));
    }
}
