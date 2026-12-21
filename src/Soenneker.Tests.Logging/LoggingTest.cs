using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Soenneker.Tests.Logging.Abstract;

namespace Soenneker.Tests.Logging;

/// <inheritdoc cref="ILoggingTest"/>
public abstract class LoggingTest : ILoggingTest
{
    /// <summary>
    /// Meant to be set within derivations
    /// </summary>
    protected Lazy<ILogger<LoggingTest>> LazyLogger { get; set; } = null!;

    private static readonly Action<ILogger, int, Exception?> _delay =
        LoggerMessage.Define<int>(LogLevel.Debug, default, "Test delay for {ms}ms...");
    private static readonly Action<ILogger, int, string, Exception?> _delayWithReason =
        LoggerMessage.Define<int, string>(LogLevel.Debug, default, "Test delay for {ms}ms ({reason})...");

    public ILogger<LoggingTest> Logger => LazyLogger.Value;

    public Task Delay(int millisecondsDelay, string? reason = null, bool log = true, CancellationToken cancellationToken = default)
    {
        if (log)
        {
            if (reason == null)
                _delay(Logger, millisecondsDelay, null);
            else
                _delayWithReason(Logger, millisecondsDelay, reason, null);
        }

        return Task.Delay(millisecondsDelay, cancellationToken);
    }
}