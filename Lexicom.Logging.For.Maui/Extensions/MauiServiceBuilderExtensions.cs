using Lexicom.Logging.Extensions;
using Lexicom.Supports.Maui;

namespace Lexicom.Logging.For.Maui.Extensions;

public static class MauiServiceBuilderExtensions
{
    /// <exception cref="ArgumentNullException"/>
    public static IMauiServiceBuilder AddLogging(this IMauiServiceBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Services.AddLexicomLogging(builder.Configuration);

        return builder;
    }
}
