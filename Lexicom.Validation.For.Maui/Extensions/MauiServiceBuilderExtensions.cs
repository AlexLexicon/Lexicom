using Lexicom.Supports.Maui;
using Lexicom.Validation.Extensions;

namespace Lexicom.Validation.For.Maui.Extensions;

public static class MauiServiceBuilderExtensions
{
    /// <exception cref="ArgumentNullException"/>
    public static IMauiServiceBuilder AddValidation(this IMauiServiceBuilder builder, Action<IValidationServiceBuilder>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Services.AddLexicomValidation(configure);

        return builder;
    }
}
