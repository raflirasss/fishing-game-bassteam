using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace BassTeam.Editor
{
    /// <summary>Uses ffmpeg to turn every recording into an OGG file with the same loudness.</summary>
    public sealed class VoiceConverter
    {
        private const int TimeoutMilliseconds = 60000;

        /// <summary>Speech at -16 LUFS. The bitexact flags give identical files for identical recordings.</summary>
        private const string Options = "-vn -map_metadata -1 -af loudnorm=I=-16:TP=-1.5:LRA=11 -ac 1 -ar 44100 "
            + "-c:a libvorbis -q:a 4 -fflags +bitexact -flags:a +bitexact";

        private readonly string program = FindProgram();

        public bool IsAvailable => program != null;

        /// <returns>False when ffmpeg cannot read the recording.</returns>
        public bool Convert(string from, string to)
        {
            var start = new ProcessStartInfo(program, $"-v error -nostdin -y -i \"{from}\" {Options} \"{to}\"")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
            };

            using (Process process = Process.Start(start))
            {
                if (!process.WaitForExit(TimeoutMilliseconds))
                {
                    process.Kill();
                    return false;
                }

                return process.ExitCode == 0 && File.Exists(to);
            }
        }

        private static string FindProgram()
        {
            // Unity keeps the PATH from when it was started, so also look at the current one.
            var targets = new[]
            {
                EnvironmentVariableTarget.Process, EnvironmentVariableTarget.User, EnvironmentVariableTarget.Machine,
            };
            return targets.Select(target => Environment.GetEnvironmentVariable("PATH", target) ?? string.Empty)
                .SelectMany(path => path.Split(Path.PathSeparator))
                .Select(folder => folder.Trim().Trim('"'))
                .Where(folder => folder.Length > 0 && folder.IndexOfAny(Path.GetInvalidPathChars()) < 0)
                .Select(folder => Path.Combine(Environment.ExpandEnvironmentVariables(folder), "ffmpeg.exe"))
                .FirstOrDefault(File.Exists);
        }
    }
}
