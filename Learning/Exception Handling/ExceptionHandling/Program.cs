using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml.Serialization;

namespace ExceptionHandling
{
    /*
    Argument / validation (caller did something wrong):
    - ArgumentException: argument is invalid (general case)
    - ArgumentNullException: argument was null but must not be
    - ArgumentOutOfRangeException: value outside allowed range
    - FormatException: text can’t be parsed into expected format (e.g., int/date/guid)
    - OverflowException: arithmetic/convert overflow (checked contexts, some conversions)

    State / usage (method called at the wrong time):
    - InvalidOperationException: object/state doesn’t allow this operation right now

    Common runtime “bugs” (you usually prevent, not throw):
    - NullReferenceException: dereferenced null (fix the code; don’t catch to “handle”)
    - IndexOutOfRangeException: bad array index (prevent via bounds checks)
    - KeyNotFoundException: missing key in Dictionary (use TryGetValue if expected)

    I/O and external systems (environment problems):
    - IOException: file/network/stream I/O failed
    - FileNotFoundException / DirectoryNotFoundException: path missing
    - UnauthorizedAccessException: no permission
    - TimeoutException: operation timed out (depends on API)

    Async/cancellation:
    - OperationCanceledException: operation canceled (usually via CancellationToken)
    - TaskCanceledException: task canceled (often a flavor of cancellation/timeout)

    “Not this” signals:
    - NotSupportedException: operation will never be supported (by design)
    - NotImplementedException: not implemented yet (temporary during development)

    When to throw:
    - Validate public inputs early: throw Argument*.
    - If state makes the call invalid: throw InvalidOperationException.
    - If feature is intentionally unavailable: throw NotSupportedException.

    When to catch:
    - Catch only when you can recover or add useful context.
    - Prefer catching specific exceptions (IOException, UnauthorizedAccessException, FormatException).
    - Let programming bugs (NullReferenceException, IndexOutOfRangeException) crash in dev so you fix the root cause.

    Golden rule:
    - “Throw specific; catch specific; don’t hide bugs.”
    */
    public class Program
    {
        public static void Main(string[] args)
        {
            CheckedExamples.Checked();
        }
    }
}
