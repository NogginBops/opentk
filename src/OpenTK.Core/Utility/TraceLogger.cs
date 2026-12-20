using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenTK.Core.Utility
{
    /// <summary>
    /// A logger that uses <see cref="Trace"/> to write messages to the debug log.
    /// </summary>
    public class TraceLogger : ILogger
    {
        /// <inheritdoc />
        public LogLevel Filter { get; set; } = LogLevel.Debug;

        void ILogger.LogInternal(string str, LogLevel level, string filePath, int lineNumber, string member)
        {
            if (level < Filter)
            {
                return;
            }

            Trace.Write($"[{level}] {member} {Path.GetFileName(filePath)}:{lineNumber} ");
            Trace.WriteLine(str);
        }

        void ILogger.Flush()
        {
            Trace.Flush();
        }
    }
}
