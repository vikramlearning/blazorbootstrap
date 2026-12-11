using BlazorBootstrap.Demo.RCL.Services.Showcase;

namespace BlazorBootstrap.Demo.RCL;

public static class RegisterServices
{
    public static IServiceCollection AddDemoServices(this IServiceCollection services)
    {
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddShowcaseServices();

        // The Localization page's app-wide text set (English until a visitor turns on Dutch).
        services.AddBlazorBootstrapTexts<DemoBlazorBootstrapTexts>();

        return services;
    }
}
