using Microsoft.Extensions.Configuration;

namespace Lexicom.Supports.Maui;

public interface IMauiServiceBuilder
{
    IServiceCollection Services { get; }
    ConfigurationManager Configuration { get; }
}
public interface IDependentMauiServiceBuilder : IMauiServiceBuilder
{
    MauiAppBuilder MauiAppBuilder { get; }
}
public class MauiServiceBuilder : IDependentMauiServiceBuilder
{
    /// <exception cref="ArgumentNullException"/>
    public MauiServiceBuilder(MauiAppBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        MauiAppBuilder = builder;
    }

    public MauiAppBuilder MauiAppBuilder { get; }
    public IServiceCollection Services => MauiAppBuilder.Services;
    public ConfigurationManager Configuration => MauiAppBuilder.Configuration;
}
