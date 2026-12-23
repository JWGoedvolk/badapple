using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Text;

namespace BadApple
{
    public class VideoFrameExtractor
    {
        public static async Task ExtractFrames(
            string inputPath,
            string outputDirectory,
            double targetFPS,
            bool shouldClearOutput = false
            )
        {
            if (!File.Exists(inputPath))
            {
                throw new FileNotFoundException("Video not found ", inputPath);
            }

            if (targetFPS <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(targetFPS));
            }

            if (Directory.Exists(outputDirectory) && shouldClearOutput)
            {
                Directory.Delete(outputDirectory, true );
            }

            Directory.CreateDirectory(outputDirectory);

            string outputPattern = Path.Combine(outputDirectory, "frame_%04d.png");

            var startInfo = new ProcessStartInfo
            {
                FileName = "ffmpeg",
                UseShellExecute = false,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            startInfo.ArgumentList.Add("-i");
            startInfo.ArgumentList.Add(inputPath);
            startInfo.ArgumentList.Add("-vf");
            startInfo.ArgumentList.Add($"fps={targetFPS.ToString()}");
            startInfo.ArgumentList.Add("-start_number");
            startInfo.ArgumentList.Add("0");
            startInfo.ArgumentList.Add(outputPattern);

            using var process = new Process
            {
                StartInfo = startInfo
            };

            process.Start();
            string error = await process.StandardError.ReadToEndAsync();
        }
    }
}
