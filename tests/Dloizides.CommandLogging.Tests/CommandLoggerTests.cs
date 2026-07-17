using Dloizides.CommandLogging;
using FastEndpoints;
using Microsoft.Extensions.Logging;
using Shouldly;

namespace Dloizides.CommandLogging.Tests;

public class CommandLoggerTests
{
    public sealed class SignupCommand : ICommand<string>
    {
        public string Username { get; set; } = "alice";
        public string Password { get; set; } = "hunter2-secret-plaintext";
        public string? Token { get; set; } = "tok_abc123";
    }

    [Fact]
    public async Task ExecuteAsync_invokes_next_and_returns_its_result()
    {
        var logger = new CapturingLogger<SignupCommand>();
        var sut = new CommandLogger<SignupCommand, string>(logger);
        var nextCalled = false;

        var result = await sut.ExecuteAsync(
            new SignupCommand(),
            () => { nextCalled = true; return Task.FromResult("done"); },
            CancellationToken.None);

        nextCalled.ShouldBeTrue();
        result.ShouldBe("done");
    }

    [Fact]
    public async Task ExecuteAsync_redacts_sensitive_property_values()
    {
        var logger = new CapturingLogger<SignupCommand>();
        var sut = new CommandLogger<SignupCommand, string>(logger);

        await sut.ExecuteAsync(
            new SignupCommand(),
            () => Task.FromResult("done"),
            CancellationToken.None);

        var allMessages = string.Join("\n", logger.Messages);
        allMessages.ShouldNotContain("hunter2-secret-plaintext");
        allMessages.ShouldNotContain("tok_abc123");
        allMessages.ShouldContain(SensitivePropertyNames.RedactedPlaceholder);
    }

    [Fact]
    public async Task ExecuteAsync_still_logs_non_sensitive_values()
    {
        var logger = new CapturingLogger<SignupCommand>();
        var sut = new CommandLogger<SignupCommand, string>(logger);

        await sut.ExecuteAsync(
            new SignupCommand(),
            () => Task.FromResult("done"),
            CancellationToken.None);

        string.Join("\n", logger.Messages).ShouldContain("alice");
    }

    [Fact]
    public async Task ExecuteAsync_skips_property_reflection_when_information_disabled()
    {
        var logger = new CapturingLogger<SignupCommand> { Enabled = false };
        var sut = new CommandLogger<SignupCommand, string>(logger);

        var result = await sut.ExecuteAsync(
            new SignupCommand(),
            () => Task.FromResult("done"),
            CancellationToken.None);

        result.ShouldBe("done");
        // The per-property reflection block is skipped when Information is disabled...
        logger.Messages.ShouldNotContain(m => m.StartsWith("Property "));
        logger.Messages.ShouldNotContain(m => m.StartsWith("Handling "));
        // ...but the terminal "Handled" summary is always emitted.
        logger.Messages.ShouldContain(m => m.StartsWith("Handled "));
    }

    private sealed class CapturingLogger<T> : ILogger<T>
    {
        public bool Enabled { get; set; } = true;
        public List<string> Messages { get; } = new();

        public IDisposable BeginScope<TState>(TState state) where TState : notnull => NullScope.Instance;

        public bool IsEnabled(LogLevel logLevel) => Enabled;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            Messages.Add(formatter(state, exception));
        }

        private sealed class NullScope : IDisposable
        {
            public static readonly NullScope Instance = new();
            public void Dispose() { }
        }
    }
}
