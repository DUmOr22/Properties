using System;

namespace Properties.Infrastructure.Tests.TestHelpers
{
    public static class DateTimeHelper
    {
        /// <summary>
        /// Truncates DateTime to milliseconds precision to match MongoDB storage
        /// MongoDB only stores milliseconds, not ticks
        /// </summary>
        public static DateTime TruncateToMilliseconds(DateTime dateTime)
        {
            return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day,
                               dateTime.Hour, dateTime.Minute, dateTime.Second,
                               dateTime.Millisecond, dateTime.Kind);
        }

        /// <summary>
        /// Creates a UTC DateTime with millisecond precision
        /// </summary>
        public static DateTime UtcNowWithMillisecondPrecision()
        {
            return TruncateToMilliseconds(DateTime.UtcNow);
        }

        /// <summary>
        /// Asserts that two DateTimes are equal within millisecond tolerance
        /// </summary>
        public static void AssertDateTimeEqual(DateTime expected, DateTime actual, string message = null)
        {
            var difference = Math.Abs((expected - actual).TotalMilliseconds);
            if (difference > 1)
            {
                throw new NUnit.Framework.AssertionException(
                    message ?? $"Expected: {expected:yyyy-MM-dd HH:mm:ss.fff}, But was: {actual:yyyy-MM-dd HH:mm:ss.fff}");
            }
        }
    }
}