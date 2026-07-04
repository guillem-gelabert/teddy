using System;
using System.IO;
using System.Linq;

namespace TeddyBench.Avalonia.Services;

/// <summary>
/// Locates the ffmpeg binary required for audio decoding/resampling on
/// Linux/macOS (see TonieAudio's CrossPlatformAudioReader/CrossPlatformResampler,
/// which shell out to ffmpeg via FFMpegCore using PATH lookup).
///
/// GUI apps launched from Finder get a minimal launchd PATH that does not
/// include Homebrew locations, so ffmpeg installed via Homebrew would not be
/// found. EnsureAvailable() probes well-known install locations and prepends
/// the containing directory to this process's PATH so FFMpegCore's ffmpeg
/// invocations work unchanged.
/// </summary>
public static class FfmpegLocator
{
    private static readonly string[] WellKnownDirectories =
    {
        "/opt/homebrew/bin", // Homebrew on Apple Silicon
        "/usr/local/bin",    // Homebrew on Intel macs, manual installs
        "/opt/local/bin",    // MacPorts
        "/usr/bin",
    };

    /// <summary>
    /// Ensures ffmpeg is reachable through PATH, fixing up PATH if it is found
    /// in a well-known location. Returns true if ffmpeg is available.
    /// </summary>
    public static bool EnsureAvailable()
    {
        if (OperatingSystem.IsWindows())
        {
            // Windows uses NAudio/MediaFoundation; ffmpeg is not required.
            return true;
        }

        if (FindOnPath() != null)
        {
            return true;
        }

        string? directory = WellKnownDirectories.FirstOrDefault(d => File.Exists(Path.Combine(d, "ffmpeg")));
        if (directory != null)
        {
            string path = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
            Environment.SetEnvironmentVariable("PATH", $"{directory}{Path.PathSeparator}{path}");
            return true;
        }

        return false;
    }

    private static string? FindOnPath()
    {
        string path = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        return path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Select(dir => Path.Combine(dir, "ffmpeg"))
            .FirstOrDefault(File.Exists);
    }
}
