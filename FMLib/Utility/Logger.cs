using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace FMLib.Utility
{
    /// <summary>
    /// Very small file logger that writes all console output and errors to a log file
    /// in the same directory as the running application.
    /// </summary>
    public static class Logger
    {
        private static readonly object _sync = new object();
        private static StreamWriter _writer;
        private static TextWriter _prevOut;
        private static TextWriter _prevErr;
        private static bool _initialized;
        private static string _logPath;

        public static string LogPath => _logPath;

        /// <summary>
        /// Initialize the logger. Creates a new session log file and optionally redirects Console.Out/Err
        /// and attaches Trace listeners so all output is captured.
        /// </summary>
        public static void Initialize(string logFileName = null, bool redirectConsole = true)
        {
            if (_initialized) return;

            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            if (string.IsNullOrWhiteSpace(logFileName))
            {
                var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                logFileName = $"fmscrambler_{timestamp}.log";
            }

            _logPath = Path.Combine(baseDir, logFileName);

            // FileShare.Read so the user can open the log while app is running
            var fs = new FileStream(_logPath, FileMode.Append, FileAccess.Write, FileShare.Read);
            _writer = new StreamWriter(fs, Encoding.UTF8) { AutoFlush = true };

            if (redirectConsole)
            {
                _prevOut = Console.Out;
                _prevErr = Console.Error;

                var multiWriter = new MultiTextWriter(_writer, _prevOut);
                Console.SetOut(multiWriter);
                Console.SetError(multiWriter);
            }

            // Also capture Trace and Debug output
            Trace.AutoFlush = true;
            try
            {
                Trace.Listeners.Add(new TextWriterTraceListener(_writer, "FileTraceListener"));
                Debug.Listeners.Add(new TextWriterTraceListener(_writer, "FileDebugListener"));
            }
            catch
            {
                // ignore if listener already added or unsupported
            }

            AppDomain.CurrentDomain.ProcessExit += (s, e) => Shutdown();
            _initialized = true;

            Info($"Logger initialized -> {_logPath}");
            try
            {
                Info($"BaseDirectory={AppDomain.CurrentDomain.BaseDirectory}");
                Info($"Environment: {Environment.OSVersion}, CLR {Environment.Version}");
            }
            catch { }
        }

        public static void Shutdown()
        {
            if (!_initialized) return;
            lock (_sync)
            {
                try { Trace.Flush(); } catch { }

                if (_prevOut != null)
                {
                    try { Console.SetOut(_prevOut); } catch { }
                }
                if (_prevErr != null)
                {
                    try { Console.SetError(_prevErr); } catch { }
                }

                try { _writer?.Flush(); } catch { }
                try { _writer?.Dispose(); } catch { }

                _initialized = false;
            }
        }

        public static void Info(string message)
        {
            Write("INFO", message);
        }

        public static void Warn(string message)
        {
            Write("WARN", message);
        }

        public static void Error(string message, Exception ex = null)
        {
            var full = ex == null ? message : message + Environment.NewLine + ex;
            Write("ERROR", full);
        }

        private static void Write(string level, string message)
        {
            if (!_initialized) return;
            lock (_sync)
            {
                var ts = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                _writer.WriteLine($"[{ts}] [{level}] {message}");
            }
        }

        /// <summary>
        /// A TextWriter that writes to multiple underlying writers.
        /// </summary>
        private sealed class MultiTextWriter : TextWriter
        {
            private readonly TextWriter _fileWriter;
            private readonly TextWriter _otherWriter;

            public MultiTextWriter(TextWriter fileWriter, TextWriter otherWriter)
            {
                _fileWriter = fileWriter;
                _otherWriter = otherWriter ?? TextWriter.Null;
            }

            public override Encoding Encoding => Encoding.UTF8;

            public override void Write(char value)
            {
                _fileWriter.Write(value);
                _otherWriter.Write(value);
            }

            public override void Write(string value)
            {
                _fileWriter.Write(value);
                _otherWriter.Write(value);
            }

            public override void WriteLine(string value)
            {
                _fileWriter.WriteLine(value);
                _otherWriter.WriteLine(value);
            }

            public override void Flush()
            {
                _fileWriter.Flush();
                _otherWriter.Flush();
            }
        }
    }
}
