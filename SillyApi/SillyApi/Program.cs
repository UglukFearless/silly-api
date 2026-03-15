using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SillyApi.Swagger;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(c =>
{
    c.OperationFilter<SillyOperationFilter>();
});
builder.Services.TryAddEnumerable(ServiceDescriptor.Transient<IApiDescriptionProvider, UnsupportedHttpMethodApiDescriptionProvider>());

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.InjectStylesheet("/swagger/style.css");
    options.InjectJavascript("/swagger/custom-http-verb.js");
});

app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
