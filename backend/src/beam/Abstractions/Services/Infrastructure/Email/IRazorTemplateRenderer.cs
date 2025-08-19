namespace Beam.Abstractions.Services.Infrastructure.Email;

/// <summary>
/// Interface for rendering Razor templates
/// </summary>
internal interface IRazorTemplateRenderer
{
    /// <summary>
    /// Renders a template with a model
    /// </summary>
    /// <typeparam name="TModel">The type of the model</typeparam>
    /// <param name="templateName">The name of the template</param>
    /// <param name="model">The model instance</param>
    /// <returns>Rendered HTML content as string</returns>
    Task<string> RenderTemplateAsync<TModel>(string templateName, TModel model);
}