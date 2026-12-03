using Lexicom.Cryptography.Extensions;
using Lexicom.Supports.Maui;

namespace Lexicom.Cryptography.For.Maui.Extensions;

public static class MauiServiceBuilderExtensions
{
    /// <exception cref="ArgumentNullException"/>
    public static IMauiServiceBuilder AddCryptography(this IMauiServiceBuilder builder, Action<ICryptographyServiceBuilder>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Services.AddLexicomCryptography(configure);

        return builder;
    }
}
