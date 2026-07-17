using FastEndpoints;

namespace Dloizides.CommandLogging;

/// <summary>
/// Registration helpers for the shared command-logging middleware.
/// </summary>
public static class CommandLoggingExtensions
{
    /// <summary>
    /// Registers the open-generic <see cref="CommandLogger{TCommand,TResult}"/> in the
    /// FastEndpoints command middleware pipeline. Call inside
    /// <c>services.AddCommandMiddleware(c =&gt; c.AddCommandLogging())</c>.
    /// </summary>
    /// <param name="config">The FastEndpoints command-middleware config.</param>
    /// <returns>The same config, for chaining.</returns>
    public static CommandMiddlewareConfig AddCommandLogging(this CommandMiddlewareConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);
        config.Register(typeof(CommandLogger<,>));
        return config;
    }
}
