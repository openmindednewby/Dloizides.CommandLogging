using System.Diagnostics;
using System.Reflection;
using FastEndpoints;
using Microsoft.Extensions.Logging;

namespace Dloizides.CommandLogging;

/// <summary>
/// FastEndpoints command-pipeline middleware that logs the command name and its
/// property values, then times execution. Property values whose names look
/// sensitive (see <see cref="SensitivePropertyNames"/>) are redacted before they
/// reach the log, so passwords/tokens/secrets never land in stdout.
/// </summary>
/// <typeparam name="TCommand">The command type flowing through the pipeline.</typeparam>
/// <typeparam name="TResult">The command result type.</typeparam>
public sealed class CommandLogger<TCommand, TResult>(ILogger<TCommand> logger)
    : ICommandMiddleware<TCommand, TResult> where TCommand : ICommand<TResult>
{
    private readonly ILogger<TCommand> _logger = logger;

    /// <inheritdoc />
    public async Task<TResult> ExecuteAsync(
        TCommand command,
        CommandDelegate<TResult> next,
        CancellationToken ct)
    {
        var commandName = command.GetType().Name;
        if (_logger.IsEnabled(LogLevel.Information))
        {
            LogCommandProperties(command, commandName);
        }

        var sw = Stopwatch.StartNew();
        var result = await next().ConfigureAwait(false);
        sw.Stop();

        _logger.LogInformation(
            "Handled {CommandName} with {Result} in {ElapsedMs} ms",
            commandName, result, sw.ElapsedMilliseconds);

        return result;
    }

    private void LogCommandProperties(TCommand command, string commandName)
    {
        _logger.LogInformation("Handling {RequestName}", commandName);

        // Reflection! Could be a performance concern on hot paths.
        var props = command.GetType().GetProperties();
        foreach (var prop in props)
        {
            var value = prop.GetValue(command, null);
            if (value is not null && SensitivePropertyNames.IsSensitive(prop.Name))
            {
                value = SensitivePropertyNames.RedactedPlaceholder;
            }

            _logger.LogInformation("Property {Property} : {@Value}", prop.Name, value);
        }
    }
}
