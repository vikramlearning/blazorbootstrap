using BlazorBootstrap;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Microsoft.Extensions.DependencyInjection;

public static class Config
{
    #region Methods

    /// <summary>
    /// Adds a bootstrap providers and component mappings.
    /// </summary>
    /// <param name="services"></param>
    /// <returns>IServiceCollection</returns>
    public static IServiceCollection AddBlazorBootstrap(this IServiceCollection services)
    {
        services.AddScoped<BreadcrumbService>();
        services.AddScoped<ModalService>();
        services.AddScoped<PreloadService>();
        services.AddScoped<ToastService>();

        services.AddScoped<PdfViewerJsInterop>();
        services.AddScoped<RichTextEditorJsInterop>();
        services.AddScoped<SortableListJsInterop>();
        services.AddScoped<ThemeSwitcherJsInterop>();

        services.TryAddScoped<BlazorBootstrapTexts>();

        return services;
    }

    /// <summary>
    /// Registers an app-wide set of built-in texts that replaces the English defaults of every Blazor Bootstrap component.
    /// A value set on a component instance still wins over it.
    /// </summary>
    /// <typeparam name="TTexts">The app's class derived from <see cref="BlazorBootstrapTexts" />.</typeparam>
    /// <param name="services">The service collection.</param>
    /// <returns>IServiceCollection</returns>
    [AddedVersion("4.2.0")]
    [Description("Registers an app-wide set of built-in texts that replaces the English defaults of every Blazor Bootstrap component.")]
    public static IServiceCollection AddBlazorBootstrapTexts<TTexts>(this IServiceCollection services)
        where TTexts : BlazorBootstrapTexts
    {
        services.Replace(ServiceDescriptor.Scoped<BlazorBootstrapTexts, TTexts>());

        return services;
    }

    #endregion
}
