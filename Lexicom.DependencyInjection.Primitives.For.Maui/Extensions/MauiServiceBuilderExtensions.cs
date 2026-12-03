using Lexicom.DependencyInjection.Primitives.Extensions;
using Lexicom.Supports.Maui;

namespace Lexicom.DependencyInjection.Primitives.For.Maui.Extensions;

public static class MauiServiceBuilderExtensions
{
    /// <exception cref="ArgumentNullException"/>
    public static IMauiServiceBuilder AddPrimitives(this IMauiServiceBuilder builder, Action<IDependencyInjectionPrimitivesServiceBuilder>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Services.AddLexicomDependencyInjectionPrimitives(configure);

        return builder;
    }
}
