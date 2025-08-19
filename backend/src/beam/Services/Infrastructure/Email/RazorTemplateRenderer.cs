using Beam.Abstractions;
using Beam.Abstractions.Services.Infrastructure.Email;
using RazorLight;
using System.Dynamic;

namespace Beam.Services.Infrastructure.Email;

internal class RazorTemplateRenderer : IRazorTemplateRenderer
{
    private readonly IRazorLightEngine _engine;
    private const string TemplateNamespace = "Beam.Services.Infrastructure.Email.Templates";

    public RazorTemplateRenderer()
    {
        _engine = new RazorLightEngineBuilder()
            .UseEmbeddedResourcesProject(AssemblyReference.Assembly)
            .UseMemoryCachingProvider()
            .Build();
    }

    public async Task<string> RenderTemplateAsync<TModel>(string templateName, TModel model)
    {
        try
        {
            var templatePath = $"{TemplateNamespace}.{templateName}.cshtml";

            dynamic viewBag = new ExpandoObject();
            viewBag.Layout = $"{TemplateNamespace}._Layout.cshtml";

            return await _engine.CompileRenderAsync(templatePath, model, viewBag);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to render template '{templateName}'", ex);
        }
    }
}